
using SecureTaskAPI.Models.DTOs;
using SecureTaskAPI.Models.DTOs.SecureTaskAPI.Models.DTOs;

namespace SecureTaskAPI.Interfaces.IManager
{
    public interface IAuthManager
    {
        Task<Result<UserResponse>> RegisterAsync(Register dto);
        Task<Result<AuthResponse>> LoginAsync(Login dto);
        Task<Result> AssignRoleAsync(string userId, string role);
        Task<Result<UserResponse>> GetUserByIdAsync(string userId);
        Task<Result<List<string>>> GetUserRolesAsync(string userId);
        Task<Result<List<UserResponse>>> GetUsersByRoleAsync(string role);
        Task<Result<UserResponse>> UpdateUserAsync(string userId, UpdateUser dto);
        Task<Result> DeleteUserAsync(string userId);
    }
}
