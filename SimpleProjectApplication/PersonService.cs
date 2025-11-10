using Microsoft.Extensions.Logging;
using SimpleProject.Application.Interfaces;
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
        public async Task<bool> AddAsync(string firstName, string lastName, DateTime dateOfBirth)
        {
            var person = new Person(firstName, lastName, dateOfBirth);
            return await _personRepository.AddAsync(person);
        }
        public async Task<bool> DeleteAsync(int Id)
        {
            var person = await _personRepository.GetByIdAsync(Id);
            if (person == null)
            {
                _logger.LogError("the person with given id does not exist");
                return false;
            }
            return await _personRepository.DeleteAsync(Id);
        }
        public async Task<Person?> GetByIdAsync(int Id)
        {
           var person =  await _personRepository.GetByIdAsync(Id);
            if (person == null)
            {
                _logger.LogError("the person with given id does not exist");
                throw new Exception();

            }
            return person;
        }
        public async Task<List<Person>> GetAllAsync()
        {
            return await _personRepository.GetAllAsync();
        }
        public async Task<bool> UpdateAsync(Person p)
        {
           var person= await _personRepository.GetByIdAsync(p.Id);
            if (person == null)
            {
                _logger.LogError("NNNOOO");
                throw new Exception();
            }
            return await  _personRepository.UpdateAsync(p);
        }
    }


}
