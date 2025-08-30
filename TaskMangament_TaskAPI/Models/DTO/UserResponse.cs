namespace TaskMangament_TaskAPI.Models.DTO
{
    public class UserResponse
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public List<RoleResponse>? Role { get; set; }
        public List<TaskResponse>? Tasks { get; set; } = new List<TaskResponse>();
    }
}
