using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Models.DTO;
using TaskMangament_TaskAPI.Repository.IRepository;
using TaskMangament_TaskAPI.Services.IService;

namespace TaskMangament_TaskAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<bool> AddUser(UserRequest userRequest)
        {
            if (userRequest == null)
            {
                throw new ArgumentNullException(nameof(userRequest));
            }
            if (string.IsNullOrEmpty(userRequest.PasswordHash))
            {
                throw new NullReferenceException(nameof(HashingPassword));
            }
            userRequest.PasswordHash = HashingPassword(userRequest.PasswordHash);
            User user = _mapper.Map<User>(userRequest);
            await _userRepository.CreateAsync(user);
            return true;
        }

        public async Task<bool> DeleteUser(int Id)
        {
            if (Id == 0)
            {
                throw new ArgumentNullException(nameof(Id));
            }
            User user = await _userRepository.GetAsync(t => t.Id == Id);
            if (user == null)
            {
                throw new NullReferenceException(nameof(user));
            }
            await _userRepository.DeleteAsync(user);
            return true;
        }

        public async Task<List<UserResponse>> GetAllUser()
        {
            var users = await _userRepository.GetAllAsync(include: t => t.Include(p => p.UserRoles).ThenInclude(p => p.Role).Include(p => p.Tasks));
            if (users == null)
            {
                throw new NullReferenceException(nameof(users));
            }
            return _mapper.Map<List<UserResponse>>(users);
        }

        public async Task<UserResponse> GetUser(int Id)
        {
            if (Id == 0)
            {
                throw new ArgumentNullException(nameof(Id));
            }
            var user = await _userRepository.GetAsync(p => p.Id == Id, include: t => t.Include(p => p.UserRoles).ThenInclude(p => p.Role).Include(p => p.Tasks));
            if (user == null)
            {
                throw new NullReferenceException(nameof(user));
            }
            return _mapper.Map<UserResponse>(user);
        }

        public async Task<UserResponse> UpdateUser(UserUpdateRequest userUpdateRequest)
        {
            if (userUpdateRequest == null || userUpdateRequest.Id == 0)
            {
                throw new NullReferenceException(nameof(userUpdateRequest));
            }
            var user = _mapper.Map<User>(userUpdateRequest);
            if (user == null)
            {
                throw new NullReferenceException(nameof(user));
            }
            if (string.IsNullOrEmpty(userUpdateRequest.PasswordHash))
            {
                throw new NullReferenceException(nameof(HashingPassword));
            }

            user.PasswordHash = HashingPassword(userUpdateRequest.PasswordHash);
            var UpdatedUser = await _userRepository.UpdateAsync(user);
            return _mapper.Map<UserResponse>(UpdatedUser);
        }
        public static string HashingPassword(string pass)
        {
            var passwordHashed = BCrypt.Net.BCrypt.HashPassword(pass);
            return passwordHashed;
        }
    }
}
