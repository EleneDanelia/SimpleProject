using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SimpleProjectInfrastructure.Configurations
{
    public class TaskConfiguration : IEntityTypeConfiguration<SimpleProjectDomain.Task>
    {
        public void Configure(EntityTypeBuilder<SimpleProjectDomain.Task> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Title).IsRequired().HasMaxLength(200);
            builder.Property(t => t.Description).IsRequired(false).HasMaxLength(200);
            builder.Property(t => t.DueDate).IsRequired(false);
            builder.Property(t => t.IsCompleted).IsRequired();
        }
    }
}
