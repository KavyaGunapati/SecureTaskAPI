using SecureTaskAPI.Interfaces.IManager;
using SecureTaskAPI.Models.DTOs;

namespace SecureTaskAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskManager _taskManager;

        public TaskService(ITaskManager taskManager)
        {
            _taskManager = taskManager;
        }

        public async Task<Result<TaskResponse>> CreateTaskAsync(CreateTask dto, string userId) => await _taskManager.CreateTaskAsync(dto, userId);
        public async Task<Result<List<TaskResponse>>> GetTasksByUserAsync(string userId) => await _taskManager.GetTasksByUserAsync(userId);
        public async Task<Result<TaskResponse>> GetTaskByIdAsync(int taskId) => await _taskManager.GetTaskByIdAsync(taskId);
        public async Task<Result<TaskResponse>> UpdateTaskAsync(int taskId, CreateTask dto, string userId) => await _taskManager.UpdateTaskAsync(taskId, dto, userId);
        public async Task<Result> DeleteTaskAsync(int taskId, string userId) => await _taskManager.DeleteTaskAsync(taskId, userId);

    }
}
