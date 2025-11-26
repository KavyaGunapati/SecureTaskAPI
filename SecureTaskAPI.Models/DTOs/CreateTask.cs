namespace SecureTaskAPI.Models.DTOs
{
    public class CreateTask
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
