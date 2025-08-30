using TaskMangament_TaskAPI.Models.DTO;

namespace TaskMangament_TaskAPI.Services.IService
{
    public interface ITaskService
    {
        Task<List<TaskResponse>> GetAllTasks(int userId);
        Task<TaskResponse> GetTask(int Id, int userId);
        Task<TaskResponse> UpdateTask(TaskUpdateRequest request, int userId);
        Task<bool> DeleteTask(int id, int userId);
        Task<bool> AddTask(TaskAddRequest request, int userId);
    }
}
