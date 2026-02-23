using Doan1.Dto;
using Doan1.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doan1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthServices _authServices;

    // Đây là constructor đúng để tiêm dịch vụ
    public AuthController(IAuthServices authServices)
    {
        _authServices = authServices;
    }

    [HttpPost("Register")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterAsync([FromBody] CreateRegisterDto dto)
    {
        var result = await _authServices.Register(dto);
        return Ok(result);
    }

    [HttpPost("Login")]
    [AllowAnonymous]
    public async Task<IActionResult> LoginAsync([FromBody] CreateLoginDto dto)
    {
        var result = await _authServices.Login(dto);
        return Ok(result);
    }

    [HttpPost("forget-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgetPasswordAsync([FromBody] ForgetPasswordEmailDto dto)
    {
        await _authServices.ForgetPassword(dto);
        return Ok();
    }
}