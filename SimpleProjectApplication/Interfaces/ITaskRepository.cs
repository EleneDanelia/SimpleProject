using SimpleProjectDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleProject.Application.Interfaces
{
    public interface ITaskRepository
    {
        public Task<bool> AddAsync(SimpleProjectDomain.Task t);
        public Task<SimpleProjectDomain.Task> GetByIdAsync(int Id);
        public Task<List<SimpleProjectDomain.Task>> GetAllAsync();
        public Task<bool> UpdateAsync(SimpleProjectDomain.Task t);
        public Task<bool> DeleteAsync(int Id);
    }
}
