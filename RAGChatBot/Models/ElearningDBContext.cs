using Microsoft.EntityFrameworkCore;

namespace RAGChatBot.Models
{
    public class ElearningDBContext: DbContext
    {
        public ElearningDBContext(DbContextOptions<ElearningDBContext> options) : base(options)
        {
        }
        public DbSet<Course> Courses { get; set; }
    }
}
