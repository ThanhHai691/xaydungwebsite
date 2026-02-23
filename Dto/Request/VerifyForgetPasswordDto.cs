namespace Doan1.Dto;

public class VerifyForgetPasswordDto
{
    public string Token { get; set; } =  string.Empty;
    public string NewPassword { get; set; } =  string.Empty;
}