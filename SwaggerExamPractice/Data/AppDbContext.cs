using Microsoft.EntityFrameworkCore;
using SwaggerExamPractice.Model;

namespace SwaggerExamPractice.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
