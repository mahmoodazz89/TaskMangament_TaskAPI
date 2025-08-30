using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Models.DTO;
using TaskMangament_TaskAPI.Services.IService;

namespace TaskMangament_TaskAPI.Controllers
{
    [Route("api/userRole")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class UserRoleController : ControllerBase
    {
        private readonly IUserRoleService _userRoleService;
        protected APIResponse _response;
        public UserRoleController(IUserRoleService userRoleService)
        {
            _userRoleService = userRoleService;
            _response = new APIResponse();
        }
        [HttpGet("{Id:int}")]
        public async Task<ActionResult<APIResponse>> GetAllUserRoles(int Id)
        {
            try
            {
                var UserRoles = await _userRoleService.GetUserRoles(Id);
                if (UserRoles == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                _response.Result = UserRoles;
                _response.StatusCode = HttpStatusCode.OK;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message };
            }
            return _response;
        }
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AddRole([FromBody] UserRoleRequest userRoleRequest)
        {
            try
            {
                if (userRoleRequest == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                bool IsAdded = await _userRoleService.AddUserToRole(userRoleRequest);
                if (!IsAdded)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                _response.Result = IsAdded;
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
        [HttpDelete]
        public async Task<ActionResult<APIResponse>> DeleteRole([FromBody] UserRoleRequest userRoleRequest)
        {
            try
            {
                if (userRoleRequest == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                bool IsDeleted = await _userRoleService.RemoveUserFromRole(userRoleRequest);
                if (!IsDeleted)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return NotFound(_response);
                }
                _response.Result = IsDeleted;
                _response.StatusCode = HttpStatusCode.OK;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message };
            }
            return _response;
        }
        [HttpPut]
        public async Task<ActionResult<APIResponse>> UpdateRole([FromBody] UserRoleRequest userRoleRequest)
        {
            try
            {
                if (userRoleRequest == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                var UpdatedRole = await _userRoleService.UpdateUserRole(userRoleRequest);
                if (UpdateRole == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return NotFound(_response);
                }
                _response.Result = UpdatedRole;
                _response.StatusCode = HttpStatusCode.OK;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string>();
            }
            return _response;
        }
    }
}
