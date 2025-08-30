namespace TaskMangament_TaskAPI.Models.DTO
{
    public class UserRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } = "user";
    }
}
