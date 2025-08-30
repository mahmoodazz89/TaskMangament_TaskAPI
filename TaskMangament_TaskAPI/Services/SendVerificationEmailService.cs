using System.Net;
using System.Net.Mail;
using TaskMangament_TaskAPI.Services.IService;

namespace TaskMangament_TaskAPI.Services
{
    public class SendVerificationEmailService : ISendVerificationEmailService
    {
        private readonly IConfiguration _configuration;
        public SendVerificationEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task SendVerificationEmail(string email, string code)
        {
            var smtpClient = new SmtpClient(_configuration["SmtpSettings:Server"])
            {
                Port = int.Parse(_configuration["SmtpSettings:Port"]),
                Credentials = new NetworkCredential(_configuration["SmtpSettings:SenderEmail"], _configuration["SmtpSettings:Password"]),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_configuration["SmtpSettings:SenderEmail"]),
                Subject = "Reset Password",
                Body = $"Your  code is: {code}\n\nPlease enter this code to verify your email address.",
                IsBodyHtml = false
            };
            mailMessage.To.Add(email);
            await smtpClient.SendMailAsync(mailMessage);
        }
        public async Task SendResetPassword(string email, string Link)
        {
            var smtpClient = new SmtpClient(_configuration["SmtpSettings:Server"])
            {
                Port = int.Parse(_configuration["SmtpSettings:Port"]),
                Credentials = new NetworkCredential(_configuration["SmtpSettings:SenderEmail"], _configuration["SmtpSettings:Password"]),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_configuration["SmtpSettings:SenderEmail"]),
                Subject = "Verify Your Email",
                Body = $"Press on link to reset your password : \n\n {Link}",
                IsBodyHtml = false
            };
            mailMessage.To.Add(email);
            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
