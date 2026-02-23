using System.Net;
using System.Text.Json;
using Doan1.Extensions;

namespace Doan1.Middlewares;

public class ExceptionMiddlewares(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception e)
        {
            await HandleExceptionAsync(context, e);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        ErrorResponse? errorResponse;

        if (exception is BusinessException businessException)
        {
            errorResponse = new ErrorResponse
            {
                Code = businessException.ErrorCode,
                Message = businessException.Message,
                StatusCode = (int)businessException.StatusCode,
            };
        }
        else
        {
            errorResponse = new ErrorResponse
            {
                Code = "Internal Server Error",
                Message = "Internal Server Error",
                StatusCode = (int)HttpStatusCode.InternalServerError,
                MessageDev = exception.Message,
            };
        }
        context.Response.StatusCode = errorResponse.StatusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        
    }
}