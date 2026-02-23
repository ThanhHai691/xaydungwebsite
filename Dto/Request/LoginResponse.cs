using Doan1.Entities;

namespace Doan1.Dto;

public class LoginResponse
{
    public User? user { get; set; }
    public string AccessToken { get; set; }
}