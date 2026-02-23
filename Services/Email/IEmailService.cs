using Doan1.Dto;
using Doan1.Dto.Response;

namespace Doan1.Services.Email;

public interface IEmailService
{
    Task<EmailResponse> SendEmailAsync(EmailRequest request);
}




