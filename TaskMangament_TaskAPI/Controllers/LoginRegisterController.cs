using Microsoft.AspNetCore.Mvc;
using System.Net;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Models.DTO;
using TaskMangament_TaskAPI.Services.IService;

namespace TaskMangament_TaskAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class LoginRegisterController : ControllerBase
    {
        private readonly IRegisterLoginService _registerLoginService;
        protected APIResponse _response;
        public LoginRegisterController(IRegisterLoginService registerLoginService)
        {
            _registerLoginService = registerLoginService;
            _response = new APIResponse();
        }
        [HttpPost("Login")]
        public async Task<ActionResult<APIResponse>> Login([FromBody] UserLoginRequest userLogin)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage)
                        .ToList();
                    _response.ErrorMessages = errors;
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return Ok(_response);
                }
                if (userLogin == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return _response;
                }
                var userLogged = await _registerLoginService.Login(userLogin);
                if (userLogged == null)
                {
                    _response.ErrorMessages = new List<string>() { "حدث خطأ في تسجيل الدخول" };
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.InternalServerError;
                    return StatusCode(500, _response);
                }

                _response.Result = userLogged;
                _response.StatusCode = HttpStatusCode.OK;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.ErrorMessages = new List<string>() { ex.Message };
                _response.IsSuccess = false;
            }
            return _response;
        }
        [HttpPost("Register")]
        public async Task<ActionResult<APIResponse>> Register([FromBody] UserRegisterRequest userRegister)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(p => p.Errors)
                        .Select(p => p.ErrorMessage)
                        .ToList();
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages = errors;
                    _response.IsSuccess = false;
                    return BadRequest(_response);
                }
                if (userRegister == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                bool IsRegisterd = await _registerLoginService.Register(userRegister);
                if (!IsRegisterd)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return NotFound(_response);
                }
                _response.Result = userRegister;
                _response.StatusCode = HttpStatusCode.OK;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.ErrorMessages = new List<string>() { ex.Message };
                _response.IsSuccess = false;
            }
            return _response;
        }
        [HttpPost("verify-email")]
        public async Task<ActionResult<APIResponse>> VerifyEmail([FromBody] VerifyEmailRequest verifyEmailRequest)
        {
            try
            {
                if (verifyEmailRequest == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                var response = await _registerLoginService.VerifyEmail(verifyEmailRequest);
                if (response == null)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.Unauthorized;
                    _response.ErrorMessages = new List<string>() { response.Message };
                    return Unauthorized(_response);
                }
                _response.Result = response.Message;
                _response.StatusCode = HttpStatusCode.OK;
                return Ok(_response);

            }
            catch (Exception ex)
            {
                _response.ErrorMessages = new List<string>() { ex.Message };
                _response.IsSuccess = false;
            }

            return _response;

        }
        [HttpPost("forget-password")]
        public async Task<ActionResult<APIResponse>> ForgetPassword([FromBody] ForgetPasswordRequest forgetPassword)
        {
            try
            {
                if (forgetPassword == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                var res = await _registerLoginService.ForgetPasswordByEmail(forgetPassword);
                if (res == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return NotFound(_response);
                }
                if (!res.IsSuccess)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ErrorMessages = new List<string>() { res.Message };
                    _response.IsSuccess = false;
                    return NotFound(_response);
                }
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = res.Message;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.ErrorMessages = new List<string>() { ex.Message };
                _response.IsSuccess = false;

            }
            return _response;
        }
        [HttpGet("validate-reset")]
        public async Task<ActionResult<APIResponse>> ValidateReset([FromQuery] int userId, [FromQuery] string code)
        {
            try
            {
                if (userId == 0 || string.IsNullOrEmpty(code))
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                var res = await _registerLoginService.ValidateLink(userId: userId, code: code);
                if (res == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return NotFound(_response);
                }
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = res;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.ErrorMessages = new List<string>() { ex.Message };
                _response.IsSuccess = false;
            }
            return _response;
        }
        [HttpPost("reset-password")]
        public async Task<ActionResult<APIResponse>> ResetPassword([FromBody] ResetPasswordRequest resetPassword)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage)
                        .ToList();
                    _response.ErrorMessages = errors;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                var reset = await _registerLoginService.ResetOldPassword(resetPassword);
                if (reset == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                if (!reset.IsSuccess)
                {
                    _response.ErrorMessages = new List<string>() { reset.Message };
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return NotFound(_response);
                }
                _response.Result = reset.Message;
                _response.IsSuccess = true;
                _response.StatusCode = HttpStatusCode.OK;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string>() { ex.Message };
            }
            return _response;
        }
    }
}
