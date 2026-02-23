using Doan1.Dto;
using Microsoft.AspNetCore.Identity.Data;

namespace Doan1.Services.Auth;

public interface IAuthServices
{
  Task<LoginResponse>  Login(CreateLoginDto dto);
  Task<LoginResponse>   Register(CreateRegisterDto dto);
  Task ForgetPassword(ForgetPasswordEmailDto dto);
  Task VerifyForgetPassword(VerifyForgetPasswordDto dto);
  Task ChangePassword(ChangePasswordDto dto);

}





