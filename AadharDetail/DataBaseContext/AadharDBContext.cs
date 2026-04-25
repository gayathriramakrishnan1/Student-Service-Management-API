using Microsoft.EntityFrameworkCore;
using AadharDetail.Entity.Model;

namespace AadharDetail.DatabaseContext
{
    public class AadharDBContext : DbContext
    {
        public AadharDBContext(DbContextOptions<AadharDBContext> options)
            : base(options)
        {
        }

        public DbSet<User> User { get; set; }
        public DbSet<Aadhar> Aadhar { get; set; }

      
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.Aadhar)
                .WithOne(a => a.User)
                .HasForeignKey<Aadhar>(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}