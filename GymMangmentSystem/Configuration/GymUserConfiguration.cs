using GymMangmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;      

namespace GymMangmentSystem.Configuration
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.Name).HasColumnType("varchar(50)");
            builder.Property(u => u.Email).HasColumnType("varchar(100)");
            builder.Property(u => u.Phone).HasColumnType("varchar(11)");

            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Phone).IsUnique();
            builder.ComplexProperty(u => u.Address);



            builder.ToTable(X =>
            {
                X.HasCheckConstraint("CK_Email", "Email LIKE '_%@_%._%'");
            });

            builder.ToTable(z => { z.HasCheckConstraint("CK_Phone", "Len(Phone) = 11 AND ( Phone LIKE '011%' or Phone LIKE '012%' or Phone LIKE '015%')"); });


        }
    }
}
