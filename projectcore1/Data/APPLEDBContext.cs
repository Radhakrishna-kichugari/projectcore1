using Microsoft.EntityFrameworkCore;

namespace projectcore1.Data
{
    public class APPLEDBContext:DbContext
    {
        public APPLEDBContext(DbContextOptions<APPLEDBContext> options) : base(options)
        {
        }
        public DbSet<Entities.Student> Students { get; set; }
        public DbSet<Entities.Course> Courses { get; set; }
        
    }
}
