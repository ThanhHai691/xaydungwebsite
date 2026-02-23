using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Doan1.Dto;
using Doan1.Entities;
using Doan1.Extensions;
using Doan1.Repositories.Repository;
using Doan1.Repositories.User;
using Doan1.Services.Email;
using Microsoft.AspNetCore.Identity.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Security.Claims;
using Doan1.Repositories.UserClaims;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;
using Utils = Doan1.Extensions.Utils;


namespace Doan1.Services.Auth;

public class AuthServices(
    IConfiguration configuration,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IEmailService emailService,
    IUserClaimsRepository UserClaimsRepository)
    : IAuthServices

{
    public async Task<LoginResponse> Login(CreateLoginDto dto)
    {

        var existedUser = await userRepository.Query().FirstOrDefaultAsync(x => x.Username == dto.UserName);
        if (existedUser is null || HashPassword(dto.Password) != existedUser.Password)
            throw new ApiBadRequestException("khong tim thay");
        var token = GenerateJwtToken(existedUser);
        return new LoginResponse
        {
          user = existedUser,
          AccessToken = token
        };
    }

  

    public async Task<LoginResponse> Register(CreateRegisterDto dto)
    {
       var existUser = await userRepository.Query().
           FirstOrDefaultAsync(x => x.Username == dto.UserName ||  x.Email == dto.Email);
       if(existUser is not null)  throw new ApiBadRequestException("khong tim thay");
       if(!Utils.IsEmail(dto.Email)) throw new  ApiBadRequestException("khong tim thay");   

       var newUser = new User
       {
           Email = dto.Email,
           Username = dto.UserName,
           Password = HashPassword(dto.Password),
       };
       userRepository.Add(newUser);
       await unitOfWork.SaveChangesAsync();
       
       await emailService.SendEmailAsync(new EmailRequest
       {
           To = dto.Email,
           Subject = "xin chao",
           Body = "xin chao",
           IsHtml = false,
           DynamicParameters = null
       });
       var token = GenerateJwtToken(newUser);
       return new LoginResponse
       {
           user = newUser,
           AccessToken = token
       };
    }

    public async Task ForgetPassword(ForgetPasswordEmailDto dto)
    {
        var linkFrontEnd = configuration["ClientUrl"];
        var userEmail = await userRepository.Query().FirstOrDefaultAsync(x => x.Email == dto.Email);
        if (userEmail is null) return;
        var existedToken = await UserClaimsRepository.Query()
            .FirstOrDefaultAsync(x => x.UserId == userEmail.Id
            && x.IsUsed == false
            && x.Expires > DateTime.UtcNow);

        var token = existedToken is not null
            ? existedToken.Token
            : Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            linkFrontEnd = linkFrontEnd + "?query=" + token;

            var emailRequest = new EmailRequest
            {
                To = dto.Email,
                Subject = "xin chao",
                Body = "xin chao",
                IsHtml = false,
                DynamicParameters = null
            };
            await emailService.SendEmailAsync(emailRequest);
            if (existedToken is null)
            {
                var newUserClaims = new UsersClaims
                {
                    UserId = userEmail.Id,
                    Type = "ForgetPassword ",
                    Payload = JsonConvert.SerializeObject(emailRequest),
                    Expires = DateTime.Now.AddMinutes(2),
                    Token = token,
                    IsUsed = false
                };
                UserClaimsRepository.Add(newUserClaims);
                await unitOfWork.SaveChangesAsync();

            }
            
    }

    public async Task VerifyForgetPassword(VerifyForgetPasswordDto dto)
    {
       var isExistedToken = await UserClaimsRepository.Query().FirstOrDefaultAsync(x =>x.Token == dto.Token
       && x.Expires < DateTime.UtcNow
       && x.IsUsed == false
       );
       
       if (isExistedToken is null) throw new ApiBadRequestException("khong tim thay");
        
       var user = await userRepository.Query().FirstOrDefaultAsync(x => x.Id == isExistedToken.UserId);
       if (user is null) throw new ApiBadRequestException("khong tim thay");
       var hashPassword = Utils.HashPassword(user.Password);
       
       user.Password = hashPassword;
       isExistedToken.IsUsed = true;
       await unitOfWork.SaveChangesAsync();
    }

    public Task ChangePassword(ChangePasswordDto dto)
    {
        throw new NotImplementedException();
    }

   

    private string HashPassword(string dtoPassword)
    {
        var data = MD5.HashData(Encoding.UTF8.GetBytes(dtoPassword));
        var sb = new  StringBuilder();
        
        foreach (var b in data)
            {
            sb.Append(b.ToString("X2"));
            }
        return sb.ToString();
        
    }

  

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Name, user.Username),
            new(JwtRegisteredClaimNames.PhoneNumber, user.Phone ?? "")
        };
        var token = new JwtSecurityToken(
            issuer: null,
            audience: null,
            claims: claims,
            expires: DateTime.UtcNow.AddYears(1),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);

    }

}

