using Microsoft.Extensions.Logging;
using SimpleProject.Application.Interfaces;
using SimpleProject.Application.Models;
using SimpleProjectDomain;

namespace SimpleProject.Application
{
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _personRepository;
        private readonly ILogger<PersonService> _logger;
        public PersonService(IPersonRepository personRepository, ILogger<PersonService> logger)
        {
            _personRepository = personRepository;
            _logger = logger;
        }
        public async Task<bool> AddAsync(AddPersonRequestModel addPersonRequestModel, CancellationToken cancellationToken)
        {
            var person = new Person(addPersonRequestModel.FirstName, addPersonRequestModel.LastName, addPersonRequestModel.DateOfBirth);
            return await _personRepository.AddAsync(person);
        }
        public async Task<bool> DeleteAsync(int Id, CancellationToken cancellationToken)
        {
            var person = await _personRepository.GetByIdAsync(person.Id);
            if (person == null)
            {
                _logger.LogError("the person with given id does not exist");
                return false;
            }
            return await _personRepository.DeleteAsync(Id);
        }
        public async Task<Person?> GetByIdAsync(int Id, CancellationToken cancellationToken)
        {
           var person =  await _personRepository.GetByIdAsync(Id, cancellationToken);
            if (person == null)
            {
                _logger.LogError("the person with given id does not exist");
                throw new Exception();

            }
            return person;
        }
        public async Task<List<Person>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _personRepository.GetAllAsync();
        }
        public async Task<bool> UpdateAsync(UpdatePersonRequestModel model, CancellationToken cancellationToken)
        {
           var person = await _personRepository.GetByIdAsync(Person.Id);
            if (person == null)
            {
                _logger.LogError("Person with given id does not exist");
                throw new Exception();
            }
            
            return await  _personRepository.UpdateAsync(person);
        }
    }


}
