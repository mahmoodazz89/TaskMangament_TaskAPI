using TaskMangament_TaskAPI.Models;

namespace TaskMangament_TaskAPI.Repository.IRepository
{
    public interface IRoleRepository : IRepository<Role>
    {
        Task<Role> UpdateAsync(Role role);
    }
}
