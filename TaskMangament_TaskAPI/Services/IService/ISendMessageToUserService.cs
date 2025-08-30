namespace TaskMangament_TaskAPI.Services.IService
{
    public interface ISendMessageToUserService
    {
        Task SendMessage(string email, string message);

    }
}
