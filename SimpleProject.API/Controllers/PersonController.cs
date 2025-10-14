using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleProject.Application.Interfaces;
using SimpleProjectDomain;

namespace SimpleProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;

        public PersonController(IPersonService personService)
        {
            _personService = personService;
        }
        [HttpPost]
        public async Task<IActionResult> AddPerson(string Name, string LastName, DateTime DateOfBirth)
        {

            var result = await _personService.AddAsync(Name, LastName, DateOfBirth);
            return Ok(result);
        }
        [HttpDelete]
        public async Task<IActionResult> DeletePerson(int Id)
        {
            var result = await _personService.DeleteAsync(Id);
            return Ok(result);
        }
        [HttpGet("{ID}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var result = await _personService.GetByIdAsync(Id);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _personService.GetAllAsync();
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> Update(Person p)
        {
            var result = await _personService.UpdateAsync(p);
            return Ok(result);
        }
    }
}
