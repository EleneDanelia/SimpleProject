using SimpleProjectDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleProject.Application.Interfaces
{
    public interface IPersonService
    {
        public Task<bool> AddAsync(string firstName, string lastName, DateTime dateOfBirth);
        public Task<bool> DeleteAsync(int id);
        public Task<Person?> GetByIdAsync(int id);
        public Task<List<Person>> GetAllAsync();
        public Task<bool> UpdateAsync(Person p);
    }
}
