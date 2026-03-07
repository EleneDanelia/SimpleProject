using Microsoft.EntityFrameworkCore;
using SimpleProject.Application.Interfaces;
using SimpleProjectDomain;
using SimpleProjectInfrastructure;

namespace SimpleProject.Infrastructure.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        protected readonly DataContext _dbContext;
        protected readonly DbSet<Person> _dbSet;
        public PersonRepository(DataContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = dbContext.Set<Person>();
        }

        public async Task<bool> AddAsync(Person p)
        {
            try
            {
                await _dbSet.AddAsync(p);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var person = await _dbSet.FindAsync(id);
            if (person == null)
            {
                return false;
            }
            try
            {
                _dbSet.Remove(person);
                await _dbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public async Task<List<Person>> GetAllAsync(CancellationToken cancellationToken)
        {
            _dbSet.AsNoTracking();
            return await _dbSet.ToListAsync(cancellationToken);
        }

        public async Task<Person?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            _dbSet.AsNoTracking();
            return await _dbSet.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<bool> UpdateAsync(Person p, CancellationToken cancellationToken)
        {
            _dbSet.Update(p);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
