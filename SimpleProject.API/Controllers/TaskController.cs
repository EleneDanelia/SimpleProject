using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleProject.Application;
using SimpleProject.Application.Interfaces;
using SimpleProject.Application.Models;

namespace SimpleProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly ILogger<TaskController> _logger;
        public TaskController(ITaskService taskService, ILogger<TaskController> logger)
        {
            _taskService = taskService;
            _logger = logger;
        }
        [HttpPost]
        public async Task<IActionResult> AddTask(AddTaskRequestModel reuqest)
        {
            _logger.LogInformation("AddTask method  has started");
            var result = await _taskService.AddAsync(reuqest.Title, reuqest.Description, reuqest.DueDate, reuqest.PersonId);
            return Ok(result);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteTask(int Id)
        {
            _logger.LogInformation("DeleteTask method  has started");
            var result = await _taskService.DeleteAsync(Id);
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> Update(SimpleProjectDomain.Task t)
        {
            _logger.LogInformation("UpdateTask method  has started");
            var result = await _taskService.UpdateAsync(t);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            _logger.LogInformation("GetAll method task has started");
            var result = await _taskService.GetAllAsync();
            return Ok(result);
        }
        [HttpGet("{ID}")]
        public async Task<IActionResult> GetById(int Id)
        {
            _logger.LogInformation("GetByIdTask method  has started");
            var result = await _taskService.GetByIdAsync(Id);
            return Ok(result);
        }
    }

}
