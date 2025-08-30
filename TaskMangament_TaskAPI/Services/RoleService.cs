using AutoMapper;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Models.DTO;
using TaskMangament_TaskAPI.Repository.IRepository;
using TaskMangament_TaskAPI.Services.IService;

namespace TaskMangament_TaskAPI.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;
        public RoleService(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }
        public async Task<bool> AddRole(RoleRequest role)
        {
            if (role == null)
            {
                throw new ArgumentNullException(nameof(role));
            }

            await _roleRepository.CreateAsync(_mapper.Map<Role>(role));
            return true;
        }

        public async Task<bool> DeleteRole(RoleRequest roleRequest)
        {
            if (roleRequest == null)
            {
                throw new ArgumentNullException();
            }
            var role = await _roleRepository.GetAsync(p => p.RoleName == roleRequest.RoleName);
            if (role == null)
            {
                throw new Exception(nameof(role));
            }
            await _roleRepository.DeleteAsync(role);
            return true;
        }

        public async Task<List<RoleResponse>> GetAllRole()
        {
            var users = await _roleRepository.GetAllAsync();
            if (users == null)
            {
                throw new Exception(nameof(users));
            }
            return _mapper.Map<List<RoleResponse>>(users);
        }

        public async Task<RoleResponse> UpdateRole(RoleRequest role)
        {
            if (role == null)
            {
                throw new ArgumentNullException(nameof(role));
            }

            var UpdatedRole = await _roleRepository.UpdateAsync(_mapper.Map<Role>(role));
            if (UpdatedRole == null)
            {
                throw new Exception(nameof(UpdatedRole));
            }
            return _mapper.Map<RoleResponse>(UpdatedRole);
        }
    }
}
