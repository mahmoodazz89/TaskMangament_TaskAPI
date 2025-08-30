using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Models.DTO;
using TaskMangament_TaskAPI.Repository.IRepository;
using TaskMangament_TaskAPI.Services.IService;


namespace TaskMangament_TaskAPI.Services
{
    public class RegisterLoginService : IRegisterLoginService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IConfiguration _configuration;
        private readonly IRoleRepository _roleRepository;
        private readonly ISendVerificationEmailService _sendVerificationEmailService;
        private readonly IVerificationCodeRepository _verificationCodeRepository;
        public RegisterLoginService(IUserRepository userRepository, IMapper mapper
            , IUserRoleRepository userRoleRepository
            , IConfiguration configuration, IRoleRepository roleRepository
            , ISendVerificationEmailService sendVerificationEmailService
            , IVerificationCodeRepository verificationCodeRepository)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _userRoleRepository = userRoleRepository;
            _configuration = configuration;
            _roleRepository = roleRepository;
            _sendVerificationEmailService = sendVerificationEmailService;
            _verificationCodeRepository = verificationCodeRepository;
        }
        public async Task<UserLoginResponse> Login(UserLoginRequest userLogin)
        {
            if (userLogin == null)
            {
                return new UserLoginResponse()
                {
                    IsSuccess = false,
                    Message = "حدث خطأ ما",
                };
            }
            var user = await _userRepository.GetAsync(p => p.Email == userLogin.Email, p => p.Include(x => x.UserRoles).ThenInclude(x => x.Role).Include(x => x.Tasks));
            if (user == null)
            {
                return new UserLoginResponse()
                {
                    IsSuccess = false,
                    Message = "الإيميل او كلمة المرور غير صحيحة"
                };
            }
            if (!user.IsEmailConfirmed)
            {
                return new UserLoginResponse()
                {
                    IsSuccess = false,
                    Message = "يجب تأكيد البريد الالكتروني"
                };
            }
            if (!BCrypt.Net.BCrypt.Verify(userLogin.Password, user.PasswordHash))
            {
                return new UserLoginResponse()
                {
                    IsSuccess = false,
                    Message = "الإيميل او كلمة المرور غير صحيحة"
                };
            }
            // generate Token
            var claims = new List<Claim>();
            //Claims.Add(new Cliam("name","value"));
            claims.Add(new Claim(ClaimTypes.Email, user.Email));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.Name));
            var roles = await _userRoleRepository.GetAllAsync(p => p.UserId == user.Id, include: p => p.Include(x => x.Role));
            foreach (UserRole role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Role.RoleName.ToString()));
            }
            //signingCredentials
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"]));
            var sc = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                    issuer: _configuration["JWT:Issuer"],
                    audience: _configuration["JWT:Audience"],
                    signingCredentials: sc,
                    claims: claims,
                    expires: DateTime.Now.AddHours(1)
                );
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenString = tokenHandler.WriteToken(token);
            var loginResponse = new UserLoginResponse()
            {
                Token = tokenString,
                Message = "لقد تم تسجيل الدخول",
                IsSuccess = true,
                User = _mapper.Map<UserResponse>(user)
            };
            return loginResponse;
        }

        public async Task<bool> Register(UserRegisterRequest userRegister)
        {
            if (userRegister == null)
            {
                throw new ArgumentNullException(nameof(userRegister));
            }
            var role = await _roleRepository.GetAsync(p => p.RoleName == userRegister.Role);
            var user = new User()
            {
                Name = userRegister.Name,
                Email = userRegister.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(userRegister.Password),
                UserRoles = new List<UserRole>() {
                    new UserRole (){
                        RoleId = role.Id
                    }
                },
                VerificationCodes = new List<VerificationCode>()
                {
                    new VerificationCode(){
                        Code = new Random().Next(100000, 999999).ToString(),
                        CreatedAt = DateTime.Now,
                        ExpiresAt = DateTime.Now.AddMinutes(2),
                        IsUsed = false,
                        Purpose = "VerificationEmail"
                    }
                }


            };
            var code = user.VerificationCodes.First().Code;
            await _userRepository.CreateAsync(user);
            try
            {
                await _sendVerificationEmailService.SendVerificationEmail(user.Email, code);
            }
            catch (Exception ex)
            {
                throw new Exception("حدث خطأ ما");
            }
            return true;
        }

        public async Task<VerifyEmailResponse> VerifyEmail(VerifyEmailRequest verify)
        {
            if (verify == null)
            {
                return new VerifyEmailResponse()
                {
                    IsSuccess = false,
                    Message = "حدث خطأ ما"
                };

            }
            var user = await _userRepository.GetAsync(p => p.Email == verify.Email, p => p.Include(u => u.VerificationCodes));
            var verificationCode = user.VerificationCodes.Where(t => !t.IsUsed).OrderByDescending(t => t.CreatedAt).FirstOrDefault();
            if (user == null)
            {
                return new VerifyEmailResponse()
                {
                    IsSuccess = false,
                    Message = "الايميل غير موجود"
                };
            }
            if (verificationCode.Code == verify.VerificationCode && verificationCode.ExpiresAt > DateTime.Now)
            {
                user.IsEmailConfirmed = true;
                verificationCode.IsUsed = true;

                await _userRepository.UpdateAsync(user);
                return new VerifyEmailResponse()
                {
                    IsSuccess = true,
                    Message = "تم التحقق من الايميل بنجاح"
                };
            }
            return new VerifyEmailResponse()
            {
                IsSuccess = false,
                Message = "خطأ في رمز التحقق"
            };
        }
        public async Task<ForgetPasswordResponse> ForgetPasswordByEmail(ForgetPasswordRequest forgetPassword)
        {
            if (forgetPassword == null)
            {
                return new ForgetPasswordResponse()
                {
                    Message = "الرجاء كتابة الايميل",
                    IsSuccess = false
                };
            }
            var user = await _userRepository.GetAsync(p => p.Email == forgetPassword.Email);
            if (user == null)
            {
                return new ForgetPasswordResponse()
                {
                    Message = "الرجاء كتابة بريد الكتروني صحيح",
                    IsSuccess = false
                };
            }
            var code = await _verificationCodeRepository.GetAsync(p => p.userId == user.Id && !p.IsUsed && p.Purpose == "PasswordReset" && p.ExpiresAt > DateTime.Now);
            if (code != null)
            {
                return new ForgetPasswordResponse()
                {
                    IsSuccess = false,
                    Message = "تم ارسال رابط تحقق مسبقا"
                };
            }
            var VerificationCode = new VerificationCode
            {
                Code = new Random().Next(100000, 999999).ToString(),
                CreatedAt = DateTime.Now,
                ExpiresAt = DateTime.Now.AddMinutes(2),
                userId = user.Id,
                Purpose = "PasswordReset",
                IsUsed = false,
            };
            await _verificationCodeRepository.CreateAsync(VerificationCode);
            var resetLink = $"{_configuration["resetPass:APIUrl"]}?userId={user.Id}&code={VerificationCode.Code}";
            try
            {
                await _sendVerificationEmailService.SendResetPassword(email: user.Email, resetLink);
            }
            catch (Exception ex)
            {
                return new ForgetPasswordResponse()
                {
                    Message = ex.Message,
                    IsSuccess = false
                };
            }

            return new ForgetPasswordResponse()
            {
                IsSuccess = true,
                Message = "تم ارسال رمز اعادة التعيين لحسابك"
            };
        }

        public async Task<ValidateLinkResponse> ValidateLink(int userId, string code)
        {
            if (userId == 0 || string.IsNullOrEmpty(code))
            {
                return new ValidateLinkResponse()
                {
                    Message = "حدث خطأ ما"
                };
            }
            var verification = await _verificationCodeRepository.GetAsync(p =>
            p.User.Id == userId
            && p.Code == code
            && p.Purpose == "PasswordReset"
            && !p.IsUsed
            && p.ExpiresAt > DateTime.Now);
            if (verification == null)
            {
                return new ValidateLinkResponse()
                {
                    Message = "رابط التحقق غير صالح"
                };
            }
            return new ValidateLinkResponse()
            {
                UserId = userId,
                Code = code,
                Message = "الرابط صحيح يمكنك الان تغيير كلمة المرور"
            };
        }

        public async Task<ResetPasswordResponse> ResetOldPassword(ResetPasswordRequest resetPassword)
        {
            if (resetPassword == null)
            {
                return new ResetPasswordResponse()
                {
                    Message = "حدث خطأ ما"
                };
            }
            var verification = await _verificationCodeRepository.GetAsync(p =>
            p.userId == resetPassword.UserId
            && p.Code == resetPassword.Code
            && !p.IsUsed
            && p.ExpiresAt > DateTime.Now
            && p.Purpose == "PasswordReset");
            if (verification == null)
            {
                return new ResetPasswordResponse()
                {
                    Message = "رابط التحقق غير صحيح , او انتهت صلاحيته"
                };
            }
            var user = await _userRepository.GetAsync(p => p.Id == resetPassword.UserId);
            if (user == null)
            {
                return new ResetPasswordResponse()
                {
                    Message = "المستخدم غير موجود"
                };
            }
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(resetPassword.NewPassword);
            verification.IsUsed = true;
            await _userRepository.UpdateAsync(user);
            await _verificationCodeRepository.UpdateVerificationCode(verification);
            return new ResetPasswordResponse()
            {
                IsSuccess = true,
                Message = "تم تغيير كلمة المرور بنجاح"
            };
        }
    }
}
