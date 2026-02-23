using System.Net;
using System.Net.Mail;
using Doan1.Dto;
using Doan1.Dto.Response;

namespace Doan1.Services.Email;

public class EmailService(IConfiguration configuration): IEmailService
{
    private readonly int _smtpPost = int.Parse(configuration["SmtpSettings:SmtpPort"] ?? "587");
    
    private readonly string _smtpHost = configuration["SmtpSettings:SmtpHost"]??
                                        throw new Exception("SmtpSettings.SmtpHost mot found"); 
    
    private readonly string _username = configuration["SmtpSettings:Username"]??
                                        throw new Exception("SmtpSettings.Username mot found");
    
    private readonly string _password = configuration["SmtpSettings:Password"]??
                                        throw new Exception("SmtpSettings.Password mot found");
    public async Task<EmailResponse> SendEmailAsync(EmailRequest request)
    {
        try
        {
            var client = CreateSmtpClinet();
            var  payload = CreateMailMessage(request);
            await client.SendMailAsync(payload);   
            
            
            return new EmailResponse
            {
                IsSuccess = true,
                Message = "Email Sent",
                ErrorDetail = null
            };
        }
        catch (Exception e)
        {
            return new EmailResponse
            {
                IsSuccess = false,
                Message = "Send email failed",
                ErrorDetail = e.Message
            };
        }
    }

    private MailMessage CreateMailMessage(EmailRequest request)
    {

        var mailMessage = new MailMessage
        {
            From = new MailAddress(_username, _username),
            Subject = request.Subject,
            Body = request.Body,
            IsBodyHtml = request.IsHtml
        };
        mailMessage.To.Add(request.To);
        return mailMessage;
    }

  

    private SmtpClient CreateSmtpClinet()
    {
        return new SmtpClient(_smtpHost, _smtpPost)
        {
            Credentials = new NetworkCredential(_username, _password),
            DeliveryMethod = SmtpDeliveryMethod.Network,
            EnableSsl = true
        };
    }
}