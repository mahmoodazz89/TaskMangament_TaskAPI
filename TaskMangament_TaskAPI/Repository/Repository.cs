using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskMangament_TaskAPI.Data;
using TaskMangament_TaskAPI.Repository.IRepository;

namespace TaskMangament_TaskAPI.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _db;
        internal DbSet<T> dbSet;
        public Repository(ApplicationDbContext db)
        {
            _db = db;
            dbSet = _db.Set<T>();
        }
        public async Task CreateAsync(T entity)
        {
            await dbSet.AddAsync(entity);
            await SaveAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            dbSet.Remove(entity);
            await SaveAsync();
        }
        //t => t.Occupancy == occupancy
        public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null
            , Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = dbSet;
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (include != null)
            {
                query = include(query);
            }
            return await query.ToListAsync();
        }
        //p => p.Include(t => t.Role)
        public async Task<T> GetAsync(Expression<Func<T, bool>>? filter = null
            , Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T>? query = dbSet;
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (include != null)
            {
                query = include(query);
            }
            return await query.FirstOrDefaultAsync();
        }

        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
