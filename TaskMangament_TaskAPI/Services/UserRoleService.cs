using AutoMapper;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Models.DTO;
using TaskMangament_TaskAPI.Repository.IRepository;
using TaskMangament_TaskAPI.Services.IService;

namespace TaskMangament_TaskAPI.Services
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IMapper _mapper;
        public UserRoleService(IUserRoleRepository userRoleRepository, IMapper mapper)
        {
            _userRoleRepository = userRoleRepository;
            _mapper = mapper;
        }
        public async Task<bool> AddUserToRole(UserRoleRequest userRole)
        {
            if (userRole == null)
            {
                throw new ArgumentNullException(nameof(userRole));
            }
            await _userRoleRepository.CreateAsync(_mapper.Map<UserRole>(userRole));
            return true;
        }

        public async Task<List<UserRoleResponse>> GetUserRoles(int Id)
        {
            if (Id == 0)
            {
                throw new ArgumentNullException(nameof(Id));
            }
            var userRoles = await _userRoleRepository.GetAllAsync(p => p.UserId == Id);
            if (userRoles == null)
            {
                throw new Exception(nameof(userRoles));
            }
            return _mapper.Map<List<UserRoleResponse>>(userRoles);
        }

        public async Task<bool> RemoveUserFromRole(UserRoleRequest userRole)
        {
            if (userRole == null)
            {
                throw new ArgumentNullException(nameof(userRole));
            }
            await _userRoleRepository.DeleteAsync(_mapper.Map<UserRole>(userRole));
            return true;
        }

        public async Task<UserRoleResponse> UpdateUserRole(UserRoleRequest userRole)
        {
            if (userRole == null)
            {
                throw new ArgumentNullException(nameof(userRole));
            }
            var UpdatedUserRole = await _userRoleRepository.UpdateRoleForUser(_mapper.Map<UserRole>(userRole));
            return _mapper.Map<UserRoleResponse>(UpdatedUserRole);
        }
    }
}
