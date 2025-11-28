using CongestionTax.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CongestionTax.Infrastructure.Data.Configurations
{
    public class TollFeeTimeConfiguration : IEntityTypeConfiguration<TollFeeTime>
    {
        public void Configure(EntityTypeBuilder<TollFeeTime> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.StartHour).IsRequired();
            builder.Property(x => x.StartMinute).IsRequired();
            builder.Property(x => x.EndHour).IsRequired();
            builder.Property(x => x.EndMinute).IsRequired();
            builder.Property(x => x.Amount).IsRequired();
        }
    }
}
