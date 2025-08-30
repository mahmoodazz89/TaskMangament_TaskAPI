using TaskMangament_TaskAPI.Models;

namespace TaskMangament_TaskAPI.Repository.IRepository
{
    public interface ITaskRepository : IRepository<TaskItem>
    {
        Task<TaskItem> UpdateAsync(TaskItem entity);
    }
}
