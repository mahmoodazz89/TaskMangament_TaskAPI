namespace TaskMangament_TaskAPI.Models.DTO
{
    public class VerifyEmailRequest
    {
        public string Email { get; set; }
        public string VerificationCode { get; set; }
    }
}
