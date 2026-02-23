using System.Net;

namespace Doan1.Extensions;

public class BusinessException(string message, HttpStatusCode statusCode, string errorCode): Exception(message)
{
    public string ErrorCode { get; } = errorCode;
    public HttpStatusCode StatusCode { get; } = statusCode;
}

public class ApiNotFoundException(string message): BusinessException(message, 
    HttpStatusCode.NotFound, "Not found");
    
    public class ApiBadRequestException(string message):BusinessException(message,
    HttpStatusCode.BadRequest, "Bad request");
    
    public class ApiUnAuthorizedException(string message):BusinessException(message,
    HttpStatusCode.Unauthorized, "Unauthorized");