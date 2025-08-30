using AutoMapper;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Models.DTO;
using TaskMangament_TaskAPI.Repository.IRepository;
using TaskMangament_TaskAPI.Services.IService;

namespace TaskMangament_TaskAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;
        private readonly ISendMessageToUserService _sendSendMessageToUserService;
        private readonly IUserRepository _userRepository;
        public TaskService(ITaskRepository taskRepository, IMapper mapper
            , ISendMessageToUserService sendSendMessageToUserService
            , IUserRepository userRepository)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
            _sendSendMessageToUserService = sendSendMessageToUserService;
            _userRepository = userRepository;
        }
        public async Task<bool> AddTask(TaskAddRequest request, int userId)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            TaskItem task = _mapper.Map<TaskItem>(request);
            task.UserId = userId;
            var user = await _userRepository.GetAsync(p => p.Id == userId);
            await _taskRepository.CreateAsync(task);
            try
            {
                await _sendSendMessageToUserService.SendMessage(user.Email, "Adding Task");
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public async Task<bool> DeleteTask(int id, int userId)
        {
            TaskItem task = await _taskRepository.GetAsync(c => c.Id == id);
            if (task == null)
            {
                return false;
            }
            if (task.UserId != userId)
            {
                throw new UnauthorizedAccessException("you not authorize to delete this task");
            }
            var user = await _userRepository.GetAsync(p => p.Id == userId);
            await _taskRepository.DeleteAsync(task);
            try
            {
                await _sendSendMessageToUserService.SendMessage(user.Email, "Deleting Task");
            }
            catch
            {
                return false;
            }
            return true;
        }

        public async Task<List<TaskResponse>> GetAllTasks(int userId)
        {
            List<TaskItem> tasks = await _taskRepository.GetAllAsync(p => p.UserId == userId);
            if (tasks == null)
            {
                throw new Exception("Some Thing Is Worng..");
            }
            return _mapper.Map<List<TaskResponse>>(tasks);
        }

        public async Task<TaskResponse> GetTask(int id, int userId)
        {
            TaskItem task = await _taskRepository.GetAsync(t => t.Id == id);
            if (task == null)
            {
                throw new ArgumentNullException("Id not exist");
            }
            if (task.UserId != userId)
            {
                throw new UnauthorizedAccessException("you not authorized access to this task");
            }
            return _mapper.Map<TaskResponse>(task);
        }


        public async Task<TaskResponse> UpdateTask(TaskUpdateRequest request, int userId)
        {
            TaskItem task = await _taskRepository.GetAsync(t => t.Id == request.Id);
            if (task == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            if (task.UserId != userId)
            {
                throw new UnauthorizedAccessException("you not authorized update this task");
            }
            task.Description = request.Description;
            task.UserId = userId;
            task.Title = request.Title;
            task.DueDate = (DateTime)request.DueDate;
            task.IsCompleted = (bool)request.IsCompleted;
            var user = await _userRepository.GetAsync(p => p.Id == userId);

            TaskItem taskUpdated = await _taskRepository.UpdateAsync(task);
            try
            {
                await _sendSendMessageToUserService.SendMessage(user.Email, "Updating Task");
            }
            catch (Exception ex)
            {
                throw new Exception("حدث خطأ ما");
            }
            return _mapper.Map<TaskResponse>(taskUpdated);
        }
    }
}
