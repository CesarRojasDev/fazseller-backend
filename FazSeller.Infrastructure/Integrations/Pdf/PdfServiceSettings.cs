namespace FazSeller.Infrastructure.Integrations.Pdf
{
    public class PdfServiceSettings
    {
        public string BaseUrl { get; set; } = string.Empty;

        // La misma que PDF_SIGNING_KEY en fazseller-pdf. No reutilizar la clave del JWT.
        public string SigningKey { get; set; } = string.Empty;

        public int TimeoutSeconds { get; set; } = 180;
    }
}
