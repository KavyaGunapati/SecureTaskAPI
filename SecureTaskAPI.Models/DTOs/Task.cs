
    namespace SecureTaskAPI.Models.DTOs
    {
        public class TaskResponse
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string? Description { get; set; }
           public string UserId { get; set; } = string.Empty;
    }

   public class CreateTask
        {
            public string Title { get; set; } = string.Empty;
            public string? Description { get; set; }
        }
    }



