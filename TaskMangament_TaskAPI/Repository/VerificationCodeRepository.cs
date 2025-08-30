using TaskMangament_TaskAPI.Data;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Repository.IRepository;

namespace TaskMangament_TaskAPI.Repository
{
    public class VerificationCodeRepository : Repository<VerificationCode>, IVerificationCodeRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public VerificationCodeRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<VerificationCode> UpdateVerificationCode(VerificationCode entity)
        {
            _dbContext.Update(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }
    }
}
