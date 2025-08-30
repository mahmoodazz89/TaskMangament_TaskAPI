using System.ComponentModel.DataAnnotations;

namespace TaskMangament_TaskAPI.Models.DTO
{
    public class UserLoginRequest
    {
        [Required(ErrorMessage = "can not be empty")]
        [EmailAddress(ErrorMessage = "plz enter valid email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "can not be empty")]
        public string Password { get; set; }
    }
}
