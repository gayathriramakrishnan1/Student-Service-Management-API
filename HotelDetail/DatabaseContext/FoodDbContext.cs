using Microsoft.EntityFrameworkCore;
using HotelDetail.Entity.Model;
namespace HotelDetail.DatabaseContext
{
    public class FoodDbContext : DbContext  
    {
        public FoodDbContext(DbContextOptions<FoodDbContext> options)
            : base(options)
        { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<CustomerFood> CustomerFoods { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerFood>()
                .HasKey(cf => new { cf.CustomerId, cf.FoodId });
        }
    }
}