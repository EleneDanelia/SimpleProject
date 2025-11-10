using Microsoft.EntityFrameworkCore;
using SimpleProject.Application.Interfaces;
using SimpleProjectInfrastructure;

namespace SimpleProject.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        protected readonly DataContext _dbContext;
        protected readonly DbSet<SimpleProjectDomain.Task> _dbSet;

        public TaskRepository(DataContext dataContext)
        {
            _dbSet = dataContext.Set<SimpleProjectDomain.Task>();
            _dbContext = dataContext;
        }
        public async Task<bool> AddAsync(SimpleProjectDomain.Task t)
        {
            await _dbSet.AddAsync(t);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int Id)
        {
            var task = await _dbSet.FindAsync(Id);
            if (task == null)
            {
                return false;
            }
            _dbSet.Remove(task);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<SimpleProjectDomain.Task>> GetAllAsync()
        {
            var tasks = _dbSet.AsNoTracking();
            return await tasks.ToListAsync();
        }
        public async Task<SimpleProjectDomain.Task> GetByIdAsync(int id)
        {
            _dbSet.AsNoTracking();
            var task = await _dbSet.FindAsync(id).AsTask();
            return task;
        }

        public async Task<bool> UpdateAsync(SimpleProjectDomain.Task t)
        {
            _dbSet.Update(t);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
