using System.Net;
using System.Net.Mail;
using TaskMangament_TaskAPI.Services.IService;

namespace TaskMangament_TaskAPI.Services
{
    public class SendMessageToUserService : ISendMessageToUserService
    {
        private readonly IConfiguration _configuration;
        public SendMessageToUserService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task SendMessage(string email, string message)
        {
            var smtpClient = new SmtpClient(_configuration["SmtpSettings:Server"])
            {
                Port = int.Parse(_configuration["SmtpSettings:Port"]),
                Credentials = new NetworkCredential(_configuration["SmtpSettings:SenderEmail"], _configuration["SmtpSettings:Password"]),
                EnableSsl = true
            };
            var mailMessage = new MailMessage()
            {
                From = new MailAddress(_configuration["SmtpSettings:SenderEmail"]),
                Subject = message,
                Body = $"you are {message} successfuly",
                IsBodyHtml = false
            };
            mailMessage.To.Add(email);
            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
