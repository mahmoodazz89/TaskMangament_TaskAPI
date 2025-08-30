using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskMangament_TaskAPI.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsEmailConfirmed { get; set; } = false;
        //public string? VerificationCode { get; set; }
        public ICollection<UserRole> UserRoles { get; set; }
        public ICollection<VerificationCode> VerificationCodes { get; set; }
        // every user have multi task 
        // every task have one user 
        public ICollection<TaskItem> Tasks { get; set; }
    }
}
