
using SecureTaskAPI.Interfaces.IManager;
using SecureTaskAPI.Interfaces.IServices;
using SecureTaskAPI.Models.DTOs;

namespace SecureTaskAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthManager _authManager;

        public AuthService(IAuthManager authManager)
        {
            _authManager = authManager;
        }

        public async Task<Result<UserResponse>> RegisterAsync(Register dto) => await _authManager.RegisterAsync(dto);
        public async Task<Result<AuthResponse>> LoginAsync(Login dto) =>await _authManager.LoginAsync(dto);
        public async Task<Result> AssignRoleAsync(string userId, string role) =>await _authManager.AssignRoleAsync(userId, role);
        public async Task<Result<UserResponse>> GetUserByIdAsync(string userId) =>await _authManager.GetUserByIdAsync(userId);
        public async Task<Result<List<string>>> GetUserRolesAsync(string userId) => await _authManager.GetUserRolesAsync(userId);
        public async Task<Result<List<UserResponse>>> GetUsersByRoleAsync(string role) => await _authManager.GetUsersByRoleAsync(role);
        public async Task<Result<UserResponse>> UpdateUserAsync(string userId, UpdateUser dto) => await _authManager.UpdateUserAsync(userId, dto);
        public async Task<Result> DeleteUserAsync(string userId) => await _authManager.DeleteUserAsync(userId);
        public async Task<Result> SignOutAsync(string userId) => await _authManager.SignOut(userId);
    }
}
