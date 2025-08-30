using AutoMapper;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Models.DTO;

namespace TaskMangament_TaskAPI
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<TaskAddRequest, TaskItem>().ReverseMap();
            CreateMap<TaskResponse, TaskItem>().ReverseMap();
            CreateMap<UserRequest, User>().ReverseMap();
            //CreateMap<UserResponse, User>().ReverseMap();
            CreateMap<User, UserResponse>()
                .ForMember(
                    dest => dest.Role, opt => opt.MapFrom(src =>
                    src.UserRoles.Select(ur => new RoleResponse
                    {
                        RoleName = ur.Role.RoleName
                    }).ToList())).ForMember(dest => dest.Tasks, opt => opt.MapFrom(src => src.Tasks.Select(ur => new TaskResponse
                    {
                        Item = ur.Title
                    }).ToList()));

            CreateMap<UserRegisterRequest, User>().ReverseMap();
            CreateMap<RoleRequest, Role>().ReverseMap();
            CreateMap<RoleResponse, Role>().ReverseMap();
            CreateMap<UserRoleRequest, UserRole>().ReverseMap();
            CreateMap<UserRoleResponse, UserRole>().ReverseMap();
        }
    }
}
