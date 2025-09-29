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
        
    }


}
