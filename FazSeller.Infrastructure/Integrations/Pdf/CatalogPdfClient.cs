using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FazSeller.Infrastructure.Integrations.Pdf
{
    // Cada petición va firmada: HMAC-SHA256 de "{timestamp}.{contenido}".
    // El servicio PDF rechaza las que no tienen firma, vencieron o cambiaron en el camino.
    public class CatalogPdfClient : ICatalogPdfClient
    {
        private const int MinKeyLength = 32;
        private const string Unavailable = "No se pudo generar el catálogo en este momento. Inténtalo de nuevo.";

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private readonly HttpClient _http;
        private readonly PdfServiceSettings _settings;
        private readonly ILogger<CatalogPdfClient> _logger;

        public CatalogPdfClient(
            HttpClient http, IOptions<PdfServiceSettings> settings, ILogger<CatalogPdfClient> logger)
        {
            _http = http;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<byte[]> GenerateAsync(CatalogPdfDocument document, CancellationToken ct = default)
        {
            if (!Uri.TryCreate(_settings.BaseUrl, UriKind.Absolute, out var baseUri)
                || _settings.SigningKey.Length < MinKeyLength)
            {
                _logger.LogError(
                    "Falta configurar PdfService:BaseUrl o PdfService:SigningKey (mínimo {MinKeyLength} caracteres).",
                    MinKeyLength);
                throw new ServiceUnavailableException(Unavailable);
            }

            var body = JsonSerializer.SerializeToUtf8Bytes(document, JsonOptions);
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);

            using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(baseUri, "/catalogs/pdf"))
            {
                Content = new ByteArrayContent(body)
            };
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            request.Headers.Add("X-FazSeller-Timestamp", timestamp);
            request.Headers.Add("X-FazSeller-Signature", Sign(timestamp, body));

            try
            {
                using var response = await _http.SendAsync(request, ct);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("El servicio PDF respondió {StatusCode}: {Body}",
                        (int)response.StatusCode, await response.Content.ReadAsStringAsync(ct));
                    throw new ServiceUnavailableException(Unavailable);
                }

                return await response.Content.ReadAsByteArrayAsync(ct);
            }
            catch (Exception ex) when (ex is HttpRequestException
                || (ex is TaskCanceledException && !ct.IsCancellationRequested))
            {
                _logger.LogError(ex, "No se pudo conectar con el servicio PDF.");
                throw new ServiceUnavailableException(Unavailable, ex);
            }
        }

        private string Sign(string timestamp, byte[] body)
        {
            using var hmac = IncrementalHash.CreateHMAC(
                HashAlgorithmName.SHA256, Encoding.UTF8.GetBytes(_settings.SigningKey));
            hmac.AppendData(Encoding.UTF8.GetBytes($"{timestamp}."));
            hmac.AppendData(body);
            return Convert.ToHexStringLower(hmac.GetHashAndReset());
        }
    }
}
