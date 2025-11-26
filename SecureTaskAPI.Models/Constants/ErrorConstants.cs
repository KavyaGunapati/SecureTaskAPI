
namespace SecureTaskAPI.Models.Constants
{
    public static class ErrorConstants
    {
        public const string UserAlreadyExist = "User Already Exist";
        public const string UserNotFound = "User not found.";
        public const string InvalidCredentials = "Invalid email or password.";
        public const string RegistrationFailed = "User registration failed.";
        public const string TaskNotFound = "Task not found.";
        public const string UnauthorizedAccess = "You are not authorized to perform this action.";
        public const string InternalServerError = "An unexpected error occurred. Please try again later.";
    }
}
