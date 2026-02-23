namespace Doan1.Dto;

public class EmailRequest
{
    public string To  { get; set; } = String.Empty;
    public string Subject { get; set; } = String.Empty;
    public string Body { get; set; } = String.Empty;
    public bool IsHtml { get; set; } = false;
    
    public Dictionary<string, string>? DynamicParameters { get; set; } = new();
    
}