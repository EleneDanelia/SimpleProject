using SimpleProject.Application.Models;
using SimpleProjectDomain;

namespace SimpleProject.Application.Interfaces
{
    public interface IPersonService
    {
        public Task<bool> AddAsync(AddPersonRequestModel addPersonRequestModel, CancellationToken cancellationToken);
        public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
        public Task<Person?> GetByIdAsync(int id, CancellationToken cancellationToken);
        public Task<List<Person>> GetAllAsync(CancellationToken cancellationToken);
        public Task<bool> UpdateAsync(UpdatePersonRequestModel p, CancellationToken cancellationToken);
    }
}
