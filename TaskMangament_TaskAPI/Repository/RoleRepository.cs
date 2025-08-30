using TaskMangament_TaskAPI.Data;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Repository.IRepository;

namespace TaskMangament_TaskAPI.Repository
{
    public class RoleRepository : Repository<Role>, IRoleRepository
    {
        private readonly ApplicationDbContext _context;
        public RoleRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Role> UpdateAsync(Role role)
        {
            _context.Update(role);
            await _context.SaveChangesAsync();
            return role;
        }
    }
}
