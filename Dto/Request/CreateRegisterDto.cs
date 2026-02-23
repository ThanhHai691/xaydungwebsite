namespace Doan1.Dto;

public class CreateRegisterDto
{
    public required string UserName { get; set; }
    public required string Password { get; set; }
    public required string Email { get; set; }
}