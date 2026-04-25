using Microsoft.EntityFrameworkCore;
using SchoolDetail.Entity.Model;

namespace SchoolDetail.DatabaseContext
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
            : base(options)
        {
        }

        public DbSet<School> School { get; set; } = null!;
        public DbSet<Student> Student { get; set; } = null!;

     
       
    }
}