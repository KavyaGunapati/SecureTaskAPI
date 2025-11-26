using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureTaskAPI.Interfaces.IServices;
using SecureTaskAPI.Models.DTOs;

namespace SecureTaskAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;

        }
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] Register dto)
        {
            var result = await _authService.RegisterAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] Login dto)
        {
            var result = await _authService.LoginAsync(dto);
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        [HttpPost("assign-role")]
        [Authorize(Roles = "Admin")] // Only Admin can assign roles
        public async Task<IActionResult> AssignRole(string userId, string role)
        {
            var result = await _authService.AssignRoleAsync(userId, role);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{userId}")]
        [Authorize] // Any authenticated user can view user details
        public async Task<IActionResult> GetUser(string userId)
        {
            var result = await _authService.GetUserByIdAsync(userId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("roles/{userId}")]
        [Authorize] // Any authenticated user can view their roles
        public async Task<IActionResult> GetUserRoles(string userId)
        {
            var result = await _authService.GetUserRolesAsync(userId);
            return (result.Success ? Ok(result) : NotFound(result));
        }

        [HttpGet("users-by-role/{role}")]
        [Authorize(Roles = "Admin")] // Only Admin can view users by role
        public async Task<IActionResult> GetUsersByRole(string role)
        {
            var result = await _authService.GetUsersByRoleAsync(role);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPut("{userId}")]
        [Authorize] //Any authenticated user can update their details
        public async Task<IActionResult> UpdateUser(string userId, [FromBody] UpdateUser dto)
        {
            var result = await _authService.UpdateUserAsync(userId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{userId}")]
        [Authorize(Roles = "Admin")] // Only Admin can delete users
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var result = await _authService.DeleteUserAsync(userId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost("signout/{userId}")]
        [Authorize] // Any authenticated user can sign out
        public async Task<IActionResult> SignOut(string userId)
        {
            var result = await _authService.SignOutAsync(userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
