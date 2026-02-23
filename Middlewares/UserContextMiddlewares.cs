using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Doan1.Extensions;
using Doan1.Repositories.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.IdentityModel.Tokens;

namespace Doan1.Middlewares;

public class UserContextMiddlewares(RequestDelegate next, IServiceProvider serviceProvider)

{
    public async Task InvokeAsync(HttpContext context, IConfiguration configuration)
    {
        try
        {
          var endpoint = context.GetEndpoint();
          if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() != null)
          {
              await next(context);
              return;
          }
          var token = context.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
          var principal = GetValueFromToken(token,configuration["Jwt:Key"]!);
          var scope = serviceProvider.CreateScope();
          var userRepository = scope.ServiceProvider.GetService<IUserRepository>() ??  
                               throw new ApiBadRequestException("khong tim thay san pham");
          var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?. Value??
                       throw new ApiBadRequestException("khong tim thay san pham");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private static ClaimsPrincipal GetValueFromToken(string token, string key)
    {
        var handler = new JwtSecurityTokenHandler();
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        var principal = handler.ValidateToken(token, validationParameters, out _);
        return principal;
    }
}

