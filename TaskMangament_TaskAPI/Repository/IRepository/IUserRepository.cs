using TaskMangament_TaskAPI.Models;

namespace TaskMangament_TaskAPI.Repository.IRepository
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> UpdateAsync(User entity);

    }
}
