using TaskMangament_TaskAPI.Models;

namespace TaskMangament_TaskAPI.Repository.IRepository
{
    public interface IUserRoleRepository : IRepository<UserRole>
    {
        Task<UserRole> UpdateRoleForUser(UserRole entity);
    }
}
