using System.Text.Json.Serialization;

namespace FazSeller.Domain.Enums
{
    public enum AttributeType
    {
        [JsonStringEnumMemberName("select")] Select = 1,
        [JsonStringEnumMemberName("text")] Text = 2,
        [JsonStringEnumMemberName("number")] Number = 3,
        [JsonStringEnumMemberName("boolean")] Boolean = 4
    }
}
