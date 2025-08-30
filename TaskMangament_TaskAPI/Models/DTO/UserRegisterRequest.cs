using System.ComponentModel.DataAnnotations;

namespace TaskMangament_TaskAPI.Models.DTO
{
    public class UserRegisterRequest
    {
        [Required(ErrorMessage = "Name Cannot be empty")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email Cannot be empty")]
        [EmailAddress(ErrorMessage = "plz Enter valid Email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password Cannot be empty")]
        public string Password { get; set; }
        [Required(ErrorMessage = "PasswordConfirmed Cannot be empty")]
        [Compare("Password", ErrorMessage = "Password not match!")]
        public string PasswordConfirmed { get; set; }
        public string Role { get; } = "user";
    }
}
