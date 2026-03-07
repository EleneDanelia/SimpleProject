using SimpleProjectDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleProject.Application.Interfaces
{
    public interface IPersonRepository
    {
        public Task<bool> AddAsync(Person p);
        public Task<Person> GetByIdAsync(int Id, CancellationToken cancellationToken);
        public Task<List<Person>> GetAllAsync();
        public Task<bool> UpdateAsync(Person p);
        public Task<bool> DeleteAsync(int Id);
       
    }
}
