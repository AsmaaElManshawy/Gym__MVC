using GymSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.DAL.FluentConfigurations
{
    public class TrainerConfiguration : GymUserConfiguration<Trainer> , IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.CreatedAt)
            .HasColumnName("HireDate")
            .HasDefaultValueSql("GETDATE()");

            // important to call the base configuration to ensure that the properties inherited from GymUser are configured properly
            base.Configure(builder);
        }
    }
}
