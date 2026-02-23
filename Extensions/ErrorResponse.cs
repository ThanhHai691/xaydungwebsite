using System.Text.Json.Serialization;

namespace Doan1.Extensions;

public class ErrorResponse
{
    public string Code { get; set; } = "unknown";
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CodeDev { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MessageDev { get; set; }
}