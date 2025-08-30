using TaskMangament_TaskAPI.Data;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Repository.IRepository;

namespace TaskMangament_TaskAPI.Repository
{
    public class TaskRepository : Repository<TaskItem>, ITaskRepository
    {
        private readonly ApplicationDbContext _db;
        public TaskRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public async Task<TaskItem> UpdateAsync(TaskItem entity)
        {
            _db.TaskItems.Update(entity);
            await _db.SaveChangesAsync();
            return entity;
        }
    }
}
