namespace SecureTaskAPI.DataAccess.Entities
{

    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string UserId { get; set; } = null!;
        public User User { get; set; }=null!;
    }

}
