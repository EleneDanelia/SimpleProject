using Microsoft.EntityFrameworkCore;
using SimpleProjectDomain;
using SimpleProjectInfrastructure.Configurations;

namespace SimpleProjectInfrastructure
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext>options) :base(options){ }
        public DbSet<Person> Persons { get; set; }
        public DbSet<SimpleProjectDomain.Task> Tasks { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PersonConfiguration());
            modelBuilder.ApplyConfiguration(new TaskConfiguration());

            base.OnModelCreating(modelBuilder);
        }

    }
}
