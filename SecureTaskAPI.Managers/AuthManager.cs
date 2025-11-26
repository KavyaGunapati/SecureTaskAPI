using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SecureTaskAPI.DataAccess.Entities;
using SecureTaskAPI.Interfaces.IManager;
using SecureTaskAPI.Interfaces.IServices;
using SecureTaskAPI.Models.Constants;
using SecureTaskAPI.Models.DTOs;

namespace SecureTaskAPI.Managers
{
    public class AuthManager:IAuthManager
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        public AuthManager(IMapper mapper, SignInManager<User> signInManager,UserManager<User> userManager,RoleManager<IdentityRole> roleManager,ITokenService tokenService) 
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        public async Task<Result> AssignRoleAsync(string userId, string role)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return new Result { Success = false, Message = ErrorConstants.UserNotFound };
                if (!await _roleManager.RoleExistsAsync(role))
                    await _roleManager.CreateAsync(new IdentityRole(role));
                var result = await _userManager.AddToRoleAsync(user, role);
                return new Result { Success = true, Message = "Role assigned to user successfully" };
            }
            catch (Exception)
            {
                return new Result { Success = false,Message= "Failed to Assign Role"};
            }
        }

        public async Task<Result> DeleteUserAsync(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return new Result { Success = false, Message = ErrorConstants.UserNotFound };
                var result = await _userManager.DeleteAsync(user);
                return new Result { Success = true, Message = "User Deleted" };
            }
            catch (Exception)
            {
                return new Result { Success = false, Message = "Failed to deleted user" };
            }
        }

        public async Task<Result<UserResponse>> GetUserByIdAsync(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return new Result<UserResponse> { Success = false, Message = ErrorConstants.UserNotFound };
                var result = _mapper.Map<UserResponse>(user);
                return new Result<UserResponse> { Success = true, Message = "User found", Data = result };
            }catch (Exception)
            {
                return new Result<UserResponse> { Success = false, Message = "Failed to get user" };
            }
        }

        public async Task<Result<List<string>>> GetUserRolesAsync(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return new Result<List<string>> { Success = false, Message = ErrorConstants.UserNotFound };
                var result = await _userManager.GetRolesAsync(user);
                return new Result<List<string>> { Success = true, Message = "User Roles Found", Data = result.ToList() };

            }
            catch (Exception )
            {
                return new Result<List<string>> { Success = false, Message = "failed to find user roles" };
            }
        }

        public async Task<Result<List<UserResponse>>> GetUsersByRoleAsync(string role)
        {
            try
            {
                var roleExist = await _roleManager.RoleExistsAsync(role);
                if (roleExist == false) return new Result<List<UserResponse>> { Success = false, Message = "No role found with this name" };
                var users = await _userManager.GetUsersInRoleAsync(role);
                var response = users.Select(u => _mapper.Map<UserResponse>(u)).ToList();
                return new Result<List<UserResponse>> { Message = $"Users in role - {role} ", Success = true, Data = response };
            }
            catch (Exception)
            {
                return new Result<List<UserResponse>> { Success=false,Message=ErrorConstants.InternalServerError};
            }
            }

        public async Task<Result<AuthResponse>> LoginAsync(Login dto)
        {
            try
            {
                var userExist = await _userManager.FindByEmailAsync(dto.Email);
                if (userExist == null) return new Result<AuthResponse> { Success = false, Message = ErrorConstants.UserNotFound };
                var signInResult = await _signInManager.PasswordSignInAsync(userExist, dto.Password, false, false);

                if (!signInResult.Succeeded)
                    return new Result<AuthResponse> { Success = false, Message = ErrorConstants.InvalidCredentials };
                var roles = await _userManager.GetRolesAsync(userExist);
                var role = roles.FirstOrDefault() ?? "User";
                var token = _tokenService.GenerateToken(userExist.UserName, role);
                var response = new AuthResponse
                {
                    Role = role,
                    Username = userExist.UserName,
                    Token = token
                };
                return new Result<AuthResponse> { Success = true, Message = "Login Successfull", Data = response };
            }
            catch (Exception)
            {
                return new Result<AuthResponse>
                {
                    Success = false,
                    Message = ErrorConstants.InternalServerError
                };
            }
}
        public async Task<Result<UserResponse>> RegisterAsync(Register dto)
        {
            try
            {
                var userExist = await _userManager.FindByEmailAsync(dto.Email);
                if (userExist != null)
                    return new Result<UserResponse> { Success = false, Message = ErrorConstants.UserAlreadyExist };

                var newUser = new User
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    UserName = dto.Email
                };

                var result = await _userManager.CreateAsync(newUser, dto.Password);
                if (!result.Succeeded)
                    return new Result<UserResponse> { Success = false, Message = ErrorConstants.RegistrationFailed };

                var roles = await _userManager.GetRolesAsync(newUser);
                var response = new UserResponse
                {
                    Id = newUser.Id,
                    FirstName = newUser.FirstName,
                    LastName = newUser.LastName,
                    Email = newUser.Email,
                    Roles = roles.ToList()
                };

                return new Result<UserResponse> { Success = true, Message = "User registered successfully", Data = response };
            }
            catch (Exception)
            {
                return new Result<UserResponse> { Success = false, Message = ErrorConstants.InternalServerError };
            }
        }

        public async Task<Result> SignOut(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return new Result { Success = false, Message = ErrorConstants.UserNotFound };
                await _signInManager.SignOutAsync();
                return new Result { Success = true, Message = "Signed out successfully" };
            }
            catch (Exception)
            {
                return new Result { Success = false, Message = ErrorConstants.InternalServerError };
            }
        }

        public async Task<Result<UserResponse>> UpdateUserAsync(string userId, UpdateUser dto)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return new Result<UserResponse> { Success = false, Message = ErrorConstants.UserNotFound };
                user.Email = !string.IsNullOrEmpty(dto.Email) ? dto.Email : user.Email;
                user.FirstName = !string.IsNullOrEmpty(dto.FirstName) ? dto.FirstName : user.FirstName;
                user.LastName = !string.IsNullOrEmpty(dto.LastName) ? dto.LastName : user.LastName;
                var result = await _userManager.UpdateAsync(user);
                return new Result<UserResponse> { Success = true, Message = "user updated successfully",Data=_mapper.Map<UserResponse>(user) };
            }
            catch (Exception)9999
            {
                return new Result<UserResponse> { Success = false, Message = ErrorConstants.InternalServerError };
            }
        }
    }
}
