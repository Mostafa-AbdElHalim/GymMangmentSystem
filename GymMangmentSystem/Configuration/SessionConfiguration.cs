using GymMangmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystem.Configuration
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("CK_SessionDuration", "EndTime > StartTime");
                x.HasCheckConstraint("CK_SessionCapacity", "Capacity BETWEEN 1 AND 25");

            });

            builder.HasOne(s => s.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
