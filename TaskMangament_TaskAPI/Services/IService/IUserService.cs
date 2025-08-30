using TaskMangament_TaskAPI.Models.DTO;

namespace TaskMangament_TaskAPI.Services.IService
{
    public interface IUserService
    {
        Task<List<UserResponse>> GetAllUser();
        Task<UserResponse> GetUser(int Id);
        Task<bool> AddUser(UserRequest userRequest);
        Task<UserResponse> UpdateUser(UserUpdateRequest userUpdateRequest);
        Task<bool> DeleteUser(int Id);

    }
}
