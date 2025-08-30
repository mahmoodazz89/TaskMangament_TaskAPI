using System.ComponentModel.DataAnnotations.Schema;

namespace TaskMangament_TaskAPI.Models
{
    public class Role
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string RoleName { get; set; }
        public ICollection<UserRole> UserRoles { get; set; }
    }
}
