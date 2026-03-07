using SimpleProject.Application.Models;
using SimpleProjectDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleProject.Application.Interfaces
{
    public interface ITaskService
    {
        public Task<bool> AddAsync(AddTaskRequestModel addTaskRequestModel);
        public Task<bool> DeleteAsync(int id);
        public Task<List<SimpleProjectDomain.Task>> GetAllAsync();
       public Task<bool> UpdateAsync(int id);
        public Task<SimpleProjectDomain.Task> GetByIdAsync(int id);
    }
}
