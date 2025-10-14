using SimpleProject.Application.Interfaces;
using SimpleProjectDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleProject.Application
{
    public class PersonService : IPersonService
    {
    private readonly IPersonRepository _personRepository;
        public PersonService(IPersonRepository personRepository)
        {
            _personRepository=personRepository;
        }
        public async Task<bool> AddAsync(string firstName, string lastName, DateTime dateOfBirth)
        {
            var person = new Person(firstName, lastName, dateOfBirth);
                return await _personRepository.AddAsync(person);
        }
        public async Task<bool> DeleteAsync(int Id)
        { 
            return await _personRepository.DeleteAsync(Id);
        }
        public async Task<Person?> GetByIdAsync(int Id)
        { 
        return await _personRepository.GetByIdAsync(Id);
        }
        public async Task<List<Person>> GetAllAsync()
        {
            return await _personRepository.GetAllAsync();
        }
        public async Task<bool> UpdateAsync(Person p)
        { 
        return await _personRepository.UpdateAsync(p);
        }
    }


}
