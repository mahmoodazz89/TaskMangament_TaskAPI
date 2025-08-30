using TaskMangament_TaskAPI.Models.DTO;

namespace TaskMangament_TaskAPI.Services.IService
{
    public interface IRoleService
    {
        Task<bool> AddRole(RoleRequest role);
        Task<List<RoleResponse>> GetAllRole();
        Task<bool> DeleteRole(RoleRequest roleRequest);
        Task<RoleResponse> UpdateRole(RoleRequest role);
    }
}
