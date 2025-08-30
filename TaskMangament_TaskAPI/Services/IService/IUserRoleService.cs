using TaskMangament_TaskAPI.Models.DTO;

namespace TaskMangament_TaskAPI.Services.IService
{
    public interface IUserRoleService
    {
        Task<bool> AddUserToRole(UserRoleRequest userRole);
        Task<bool> RemoveUserFromRole(UserRoleRequest userRole);
        Task<List<UserRoleResponse>> GetUserRoles(int Id);
        Task<UserRoleResponse> UpdateUserRole(UserRoleRequest userRole);
    }
}
