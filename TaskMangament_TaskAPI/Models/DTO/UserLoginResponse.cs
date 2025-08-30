namespace TaskMangament_TaskAPI.Models.DTO
{
    public class UserLoginResponse
    {
        public string Token { get; set; }
        public UserResponse User { get; set; }
        public bool IsSuccess { get; set; } = true;
        public string? Message { get; set; }
    }
}
