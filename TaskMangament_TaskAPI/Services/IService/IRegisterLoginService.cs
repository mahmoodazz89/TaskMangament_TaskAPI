using TaskMangament_TaskAPI.Models.DTO;

namespace TaskMangament_TaskAPI.Services.IService
{
    public interface IRegisterLoginService
    {
        Task<UserLoginResponse> Login(UserLoginRequest userLogin);
        Task<bool> Register(UserRegisterRequest userRegister);
        Task<VerifyEmailResponse> VerifyEmail(VerifyEmailRequest verify);
        Task<ForgetPasswordResponse> ForgetPasswordByEmail(ForgetPasswordRequest forgetPassword);
        Task<ValidateLinkResponse> ValidateLink(int userId, string code);
        Task<ResetPasswordResponse> ResetOldPassword(ResetPasswordRequest resetPassword);
    }
}
