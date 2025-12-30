using DemoWebAPI_2.Entity;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI_2.DATA
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
            : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Class> Classes { get; set; }
    }
}
