
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SecureTaskAPI.DataAccess.Entities;
using SecureTaskAPI.Interfaces.IManager;
using SecureTaskAPI.Interfaces.IRepository;
using SecureTaskAPI.Models.Constants;
using SecureTaskAPI.Models.DTOs;

namespace SecureTaskAPI.Managers
{
    public class TaskManager : ITaskManager
    {
        private readonly IGenericRepository<TaskItem> _repository;
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        public TaskManager(IGenericRepository<TaskItem> repository,IMapper mapper,UserManager<User> userManager)
        {
            _repository = repository;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<Result<TaskResponse>> CreateTaskAsync(CreateTask dto, string userId)
        {
            try
            {
                var userExist = await _userManager.FindByIdAsync(userId);
                if (userExist == null) return new Result<TaskResponse> { Success = false, Message = ErrorConstants.UserNotFound };
                var task=_mapper.Map<TaskItem>(dto);
                await _repository.AddAsync(task);
                return new Result<TaskResponse> { Success=true, Message = $"Task added to user {userId}",Data=_mapper.Map<TaskResponse>(task) };
            }
            catch (Exception )
            {
                return new Result<TaskResponse> { Message = ErrorConstants.InternalServerError, Success = false };
            }
        }

        public async Task<Result> DeleteTaskAsync(int taskId, string userId)
        {
            try
            {
                var userExist = await _userManager.FindByIdAsync(userId);
                if (userExist == null) return new Result { Success = false, Message = ErrorConstants.UserNotFound };
                var taskExist = await _repository.GetByIdAsync(taskId);
                if (taskExist == null) return new Result { Success = false, Message = ErrorConstants.TaskNotFound };
                await _repository.DeleteAsync(taskExist);
                return new Result { Success = true, Message = "Task deleted" };
            }
            catch (Exception)
            {
                return new Result { Success = false, Message = ErrorConstants.InternalServerError };
            }
        }

        public async Task<Result<TaskResponse>> GetTaskByIdAsync(int taskId)
        {
            try
            {
                var taskExist = await _repository.GetByIdAsync(taskId);
                if (taskExist == null) return new Result<TaskResponse> { Success = false, Message = ErrorConstants.UserNotFound };
                var response = _mapper.Map<TaskResponse>(taskExist);
                return new Result<TaskResponse> { Success = true, Message = "Task found", Data = response };
            }
            catch (Exception)
            {
                return new Result<TaskResponse> { Success = false, Message = ErrorConstants.InternalServerError };
            }
        }

        public async Task<Result<List<TaskResponse>>> GetTasksByUserAsync(string userId)
        {
            try
            {
                var userExist = await _userManager.FindByIdAsync(userId);
                if (userExist == null) return new Result<List<TaskResponse>> { Success = false, Message = ErrorConstants.UserNotFound };
                var tasks = await _repository.FindAsync(t => t.UserId == userId);
                var result = tasks.Select(t => _mapper.Map<TaskResponse>(t)).ToList();
                return new Result<List<TaskResponse>> { Success = true, Message = $"Tasks of user {userExist.UserName}", Data = result };

            }
            catch (Exception)
            {
                return new Result<List<TaskResponse>> { Success = false, Message = ErrorConstants.InternalServerError };
            }
        }

        public async Task<Result<TaskResponse>> UpdateTaskAsync(int taskId, CreateTask dto, string userId)
        {
            try
            {
                var userExist = await _userManager.FindByIdAsync(userId);
                if (userExist == null) return new Result<TaskResponse> { Success = false, Message = ErrorConstants.UserNotFound };
                var taskExist = await _repository.GetByIdAsync(taskId);
                if (taskExist == null) return new Result<TaskResponse> { Success = false, Message = ErrorConstants.TaskNotFound };
                taskExist.Title = dto.Title;
                taskExist.Description = dto.Description;
                await _repository.UpdateAsync(taskExist);
                return new Result<TaskResponse> { Success = true, Message = "Task updated", Data = _mapper.Map<TaskResponse>(taskExist) };

            }
            catch (Exception)
            {
                return new Result<TaskResponse> { Success = false, Message = ErrorConstants.TaskNotFound };
            }
        }
    }
}
