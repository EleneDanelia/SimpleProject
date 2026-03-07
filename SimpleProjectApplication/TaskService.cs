using Microsoft.Extensions.Logging;
using SimpleProject.Application.Interfaces;
using SimpleProject.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleProject.Application;

public class TaskService:ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IPersonRepository _personRepository;
    private readonly ILogger<TaskService> _logger;
    public TaskService(ITaskRepository taskRepository, IPersonRepository personRepository, ILogger<TaskService> logger)
    {
        _taskRepository = taskRepository;
        _personRepository = personRepository;
        _logger = logger;
    }

    public async Task<bool> AddAsync(AddTaskRequestModel title, AddTaskRequestModel description, AddTaskRequestModel dueDate, AddTaskRequestModel personId)
    {
        var person = await _personRepository.GetByIdAsync(person.Id);
        if (person == null)
        {
            return false;
        }
        var task = new SimpleProjectDomain.Task(AddTaskRequestModel.title, AddTaskRequestModel.description, AddTaskRequestModel.dueDate);
        var result= await _taskRepository.AddAsync(task);
         return result;
    }
    public async Task<bool> DeleteAsync(int Id)
    {
        var task = await _taskRepository.GetByIdAsync(Id);
        if (task == null)
        {
            _logger.LogError("No");
            throw new Exception();

        }
        return await _taskRepository.DeleteAsync(Id);
    }

    public async Task<List<SimpleProjectDomain.Task>> GetAllAsync()
    {
        return await _taskRepository.GetAllAsync();
    }

    public async Task<bool> UpdateAsync(SimpleProjectDomain.Task t)
    {
        return await _taskRepository.UpdateAsync(t);
    }
    public async Task<SimpleProjectDomain.Task> GetByIdAsync(int Id)
    {
        return await _taskRepository.GetByIdAsync(Id);

    }
}
