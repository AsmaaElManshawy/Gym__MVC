using GymSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.DAL.FluentConfigurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            // Email must have '@' and  '.'  and have characters before and after them 
            builder.ToTable(tb => tb.HasCheckConstraint("EmailChexk", "Email like '_%@_%._%'"));
            builder.ToTable(tb => tb.HasCheckConstraint("PhoneChexk", "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')"));
        
            builder.OwnsOne(x => x.Address, a =>
            {
                a.Property(p => p.Street).HasColumnName("Street").HasColumnType("varchar").HasMaxLength(30);
                a.Property(p => p.City).HasColumnName("City").HasColumnType("varchar").HasMaxLength(30);

            });

        }
    }
}
