using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Doan1.Extensions;

public class Utils
{
    public static bool IsEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) 
        {
            return false;
        }
        const string pattern =  @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        
    }

    public static string HashPassword(string password)
    {
        var data = MD5.HashData(Encoding.UTF8.GetBytes(password));
        var sb = new StringBuilder();
        foreach (var b in data)
        {
            sb.Append(b.ToString("x2"));
        }
        return sb.ToString();
        
    }

   
}