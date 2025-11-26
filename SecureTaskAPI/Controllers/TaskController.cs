using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SecureTaskAPI.Models.DTOs;

namespace SecureTaskAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTask dto, [FromQuery] string userId)
        {
            var result=await _taskService.CreateTaskAsync(dto, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetTasksByUser(string userId)
        {
            var result=await _taskService.GetTasksByUserAsync(userId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("{taskId}")]
        public async Task<IActionResult> GetTaskById(int taskId)
        {
            var result=await _taskService.GetTaskByIdAsync(taskId);
            return result.Success ? Ok(result) :NotFound(result);
        }

        [HttpPut("{taskId}")]
        public async Task<IActionResult> UpdateTask(int taskId, [FromBody] CreateTask dto, [FromQuery] string userId)
        {
            var result=await _taskService.UpdateTaskAsync(taskId, dto, userId);
            return (result.Success ? Ok(result) :BadRequest(result));
        }

        [HttpDelete("{taskId}")]
        public async Task<IActionResult> DeleteTask(int taskId, [FromQuery] string userId)
        {
            var result=await _taskService.DeleteTaskAsync(taskId, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

    }
}
