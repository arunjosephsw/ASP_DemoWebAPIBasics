using Microsoft.EntityFrameworkCore;
using ASP_DemoWebAPIBasics.Models;

namespace ASP_DemoWebAPIBasics.DAL
{
    public class DemoWebAPIBasicsDbContext : DbContext
    {
        public DemoWebAPIBasicsDbContext(DbContextOptions<DemoWebAPIBasicsDbContext> options) : base(options)
        {
        }
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Order>()
        .Property(x => x.Amount)
        .HasPrecision(18, 2);
}
        public DbSet<Order> Orders { get; set; }
    }
}
