using HelloFromDocker.Domain;
using Microsoft.EntityFrameworkCore;

namespace HelloFromDocker;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    
}
