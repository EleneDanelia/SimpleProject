using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleProjectDomain;

namespace SimpleProjectInfrastructure.Configurations
{
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {

        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.HasKey(p => p.Id);
            builder.HasMany(p => p.Tasks)
                .WithOne()
                .HasForeignKey(t => t.PersonId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
