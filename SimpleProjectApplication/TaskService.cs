using SimpleProject.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleProject.Application;

public class TaskService:ITaskService
{
    public ITaskRepository _taskRepository;
    public IPersonRepository _personRepository;

    public TaskService(ITaskRepository taskRepository, IPersonRepository personRepository)
    {
        _taskRepository = taskRepository;
        _personRepository = personRepository;
    }

    public async Task<bool> AddAsync(string title, string description, DateTime dueDate, int personId)
    {
      var person= await _personRepository.GetAllAsync();
        if (person == null)
        {
            return false;
        }
        var task = new SimpleProjectDomain.Task( title, description, dueDate);
        var result= await _taskRepository.AddAsync(task);
         return result;
    }
    public async Task<bool> DeleteAsync(int Id)
    {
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
