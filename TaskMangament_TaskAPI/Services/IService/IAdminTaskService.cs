using TaskMangament_TaskAPI.Models.DTO;

namespace TaskMangament_TaskAPI.Services.IService
{
    public interface IAdminTaskService
    {
        Task<List<TaskResponse>> GetAllTasks();
        Task<TaskResponse> GetTask(int Id);
        Task<TaskResponse> UpdateTask(TaskUpdateRequest request);
        Task<bool> DeleteTask(int id);
        Task<bool> AddTask(TaskAddRequest request);
    }
}
