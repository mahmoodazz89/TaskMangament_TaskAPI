namespace TaskMangament_TaskAPI.Services.IService
{
    public interface ISendVerificationEmailService
    {
        Task SendVerificationEmail(string email, string code);
        Task SendResetPassword(string email, string Link);
    }
}
