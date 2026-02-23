namespace Doan1.Dto.Response;

public class EmailResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } =  string.Empty;
    public string? ErrorDetail { get; set; } 
    
}