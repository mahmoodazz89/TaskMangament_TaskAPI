using TaskMangament_TaskAPI.Models;

namespace TaskMangament_TaskAPI.Repository.IRepository
{
    public interface IVerificationCodeRepository : IRepository<VerificationCode>
    {
        Task<VerificationCode> UpdateVerificationCode(VerificationCode entity);
    }
}
