using System.ComponentModel.DataAnnotations;

namespace TaskMangament_TaskAPI.Models.DTO
{
    public class ForgetPasswordRequest
    {
        [Required]
        public string Email { get; set; }
    }
}
