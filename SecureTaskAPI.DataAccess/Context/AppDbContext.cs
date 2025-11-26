using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SecureTaskAPI.DataAccess.Entities;

namespace SecureTaskAPI.DataAccess.Context
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {  
        }
        public DbSet<TaskItem> TaskItems { get; set; }
    }
}
