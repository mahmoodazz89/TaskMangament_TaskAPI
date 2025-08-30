using AutoMapper;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Models.DTO;
using TaskMangament_TaskAPI.Repository.IRepository;
using TaskMangament_TaskAPI.Services.IService;

namespace TaskMangament_TaskAPI.Services
{
    public class AdminTaskService : IAdminTaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;
        public AdminTaskService(ITaskRepository taskRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }
        public async Task<bool> AddTask(TaskAddRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            TaskItem task = _mapper.Map<TaskItem>(request);
            await _taskRepository.CreateAsync(task);
            return true;
        }

        public async Task<bool> DeleteTask(int id)
        {
            TaskItem task = await _taskRepository.GetAsync(c => c.Id == id);
            if (task == null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            await _taskRepository.DeleteAsync(task);
            return true;
        }

        public async Task<List<TaskResponse>> GetAllTasks()
        {
            List<TaskItem> tasks = await _taskRepository.GetAllAsync();
            if (tasks == null)
            {
                throw new Exception("Some Thing Is Worng..");
            }
            return _mapper.Map<List<TaskResponse>>(tasks);
        }

        public async Task<TaskResponse> GetTask(int id)
        {
            TaskItem task = await _taskRepository.GetAsync(t => t.Id == id);
            if (task == null)
            {
                throw new ArgumentNullException("Id not exist");
            }
            return _mapper.Map<TaskResponse>(task);
        }


        public async Task<TaskResponse> UpdateTask(TaskUpdateRequest request)
        {
            TaskItem task = await _taskRepository.GetAsync(t => t.Id == request.Id);
            if (task == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            TaskItem taskUpdated = await _taskRepository.UpdateAsync(task);
            return _mapper.Map<TaskResponse>(taskUpdated);
        }
    }
}
