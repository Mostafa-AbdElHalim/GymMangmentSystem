using GymMangmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystem.Configuration
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>

    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()").HasColumnName("CreatedAt");
            builder.Property(p => p.UpdatedAt).HasDefaultValueSql("GETDATE()").HasColumnName("UpdatedAt");


            builder.ToTable(x =>
            {
                x.HasCheckConstraint("CK_Duration", "DurationDays BETWEEN 1 AND 365");

            });
        }

    }
}
