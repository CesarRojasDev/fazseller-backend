using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    internal static class JsonbExtensions
    {
        private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = { new JsonStringEnumConverter() }
        };

        // Guarda la propiedad completa como jsonb. El valor se reemplaza entero, nunca se modifica en su lugar.
        public static PropertyBuilder<T> HasJsonbConversion<T>(this PropertyBuilder<T> property, string defaultJson)
            where T : class =>
            property
                .HasColumnType("jsonb")
                .HasDefaultValueSql($"'{defaultJson}'::jsonb")
                .HasConversion(
                    value => Serialize(value),
                    json => Deserialize<T>(json),
                    new ValueComparer<T>(
                        (a, b) => Serialize(a) == Serialize(b),
                        value => Serialize(value).GetHashCode(),
                        value => value));

        private static string Serialize<T>(T? value) => JsonSerializer.Serialize(value, Options);
        private static T Deserialize<T>(string json) => JsonSerializer.Deserialize<T>(json, Options)!;
    }
}
