using GymSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.DAL.FluentConfigurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(tb => 
            { 
            tb.HasCheckConstraint("SessionCapacityCheck", "Capacity Between 1 and 25");
            tb.HasCheckConstraint("SessionDateCheck", "StartDate < EndDate");
            });

        }
    }
}
