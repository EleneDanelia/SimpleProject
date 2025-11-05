using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleProject.Application;
using SimpleProject.Application.Interfaces;

namespace SimpleProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }
        [HttpPost]
        public async Task<IActionResult> AddTask(string Tittle, string Description, DateTime DueDate, int PersonId)
        {
            var result = await _taskService.AddAsync(Tittle, Description, DueDate, PersonId);
            return Ok(result);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteTask(int Id)
        {
            var result = await _taskService.DeleteAsync(Id);
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> Update(SimpleProjectDomain.Task t)
        {
            var result = await _taskService.UpdateAsync(t);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _taskService.GetAllAsync();
            return Ok(result);
        }
        [HttpGet("{ID}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var result = await _taskService.GetByIdAsync(Id);
            return Ok(result);
        }
    }

}
