using System.Text.Json.Serialization;

namespace RevueCraftersApiTests.DTOs;

public class ApiResponseDTO
{
    [JsonPropertyName("msg")]
    public string Msg { get; set; }

    [JsonPropertyName("id")]
    public string RevueId { get; set; }
}
