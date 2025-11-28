using CongestionTax.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CongestionTax.Infrastructure.Data.Configurations
{
    public class TollFreeVehicleConfiguration : IEntityTypeConfiguration<TollFreeVehicle>
    {
        public void Configure(EntityTypeBuilder<TollFreeVehicle> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.VehicleType)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(x => x.VehicleType)
                .IsUnique();
        }
    }
}
