using TaskMangament_TaskAPI.Data;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Repository.IRepository;

namespace TaskMangament_TaskAPI.Repository
{
    public class UserRoleRepository : Repository<UserRole>, IUserRoleRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRoleRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<UserRole> UpdateRoleForUser(UserRole entity)
        {
            _context.UserRoles.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}
