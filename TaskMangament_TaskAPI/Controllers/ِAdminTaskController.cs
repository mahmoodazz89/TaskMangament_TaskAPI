using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using TaskMangament_TaskAPI.Models;
using TaskMangament_TaskAPI.Models.DTO;
using TaskMangament_TaskAPI.Services.IService;

namespace TaskMangament_TaskAPI.Controllers
{
    [ApiController]
    [Route("api/adminTask")]
    [Authorize(Roles = "admin")]
    public class AdminTaskController : ControllerBase
    {
        protected APIResponse _response;
        private readonly IAdminTaskService _taskService;
        public AdminTaskController(IAdminTaskService AdmintaskService)
        {
            _taskService = AdmintaskService;
            _response = new();
        }
        [HttpGet]
        public async Task<ActionResult<APIResponse>> GetAllTasks()
        {
            try
            {
                _response.Result = await _taskService.GetAllTasks();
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
        [HttpGet("{Id:int}")]
        public async Task<ActionResult<APIResponse>> GetTask(int Id)
        {
            try
            {
                if (Id == 0)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return Ok(_response);
                }
                _response.Result = await _taskService.GetTask(Id);
                if (_response.Result == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return Ok(_response);
                }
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
        [HttpPost]
        public async Task<ActionResult<APIResponse>> CreateTask([FromBody] TaskAddRequest taskAddRequest)
        {
            try
            {
                if (taskAddRequest == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return Ok(_response);
                }
                var IsAdding = await _taskService.AddTask(taskAddRequest);
                if (!IsAdding)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return Ok(_response);
                }
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = IsAdding;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new() { ex.Message };
            }
            return _response;
        }
        [HttpDelete("{Id:int}")]
        public async Task<ActionResult<APIResponse>> DeleteTask(int Id)
        {
            try
            {
                if (Id == 0)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                bool IsDeleted = await _taskService.DeleteTask(Id);
                if (!IsDeleted)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return NotFound(_response);
                }
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = IsDeleted;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.ErrorMessages = new List<string>() { ex.Message };
                _response.IsSuccess = false;
            }
            return _response;
        }
        [HttpPut]
        public async Task<ActionResult<APIResponse>> UpdateTask([FromBody] TaskUpdateRequest taskUpdateRequest)
        {
            try
            {
                if (taskUpdateRequest == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                var UpdatedTask = await _taskService.UpdateTask(taskUpdateRequest);
                if (UpdatedTask == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return NotFound(_response);
                }
                _response.Result = UpdatedTask;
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
    }
}
