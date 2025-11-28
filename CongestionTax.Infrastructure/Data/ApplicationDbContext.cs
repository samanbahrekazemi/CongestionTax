using CongestionTax.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CongestionTax.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<TollFeeTime> TollFeeTimes { get; set; }
        public DbSet<TollFreeVehicle> TollFreeVehicles { get; set; }
        public DbSet<TollFreeDate> TollFreeDates { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);

        }
    }
}
