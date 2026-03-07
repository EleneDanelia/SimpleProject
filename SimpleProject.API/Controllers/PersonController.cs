using Microsoft.AspNetCore.Mvc;
using SimpleProject.Application.Interfaces;
using SimpleProject.Application.Models;
using SimpleProjectDomain;

namespace SimpleProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;
        private readonly ILogger <PersonController> _logger;
        public PersonController(IPersonService personService, ILogger<PersonController> logger)
        {
            _personService = personService;
            _logger = logger;
        }
        [HttpPost]
        public async Task<IActionResult> AddPerson(AddPersonRequestModel addPersonRequestModel, CancellationToken cancellationToken)
        {
            var result = await _personService.AddAsync(addPersonRequestModel );
   
            return Ok(result);
          
        }
        [HttpDelete]
        public async Task<IActionResult> DeletePerson(int Id)
        {
           
            var result = await _personService.DeleteAsync(Id);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }
        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            _logger.LogInformation("GetByIdPerson method  has started");
            var result = await _personService.GetByIdAsync(Id);
            if (result == null)
            { 
                return BadRequest();
            }
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("GetAll method has started");
            var result = await _personService.GetAllAsync();
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdatePersonRequestModel p)
        {
            _logger.LogInformation("Update method has started");
            var result = await _personService.UpdateAsync(p);
           
            return Ok(result);
        }
    }
}
