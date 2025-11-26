
using SecureTaskAPI.Models.DTOs;

namespace SecureTaskAPI.Interfaces.IManager
{
    public interface ITaskManager
    {
        Task<Result<TaskResponse>> CreateTaskAsync(CreateTask dto, string userId);
        Task<Result<List<TaskResponse>>> GetTasksByUserAsync(string userId);
        Task<Result<TaskResponse>> UpdateTaskAsync(int taskId, CreateTask dto, string userId);
        Task<Result> DeleteTaskAsync(int taskId, string userId);
        Task<Result<TaskResponse>> GetTaskByIdAsync(int taskId);
    }
}
