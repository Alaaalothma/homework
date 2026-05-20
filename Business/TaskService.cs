using System.Collections.Generic;
using NTierTodoApp.Models;
using NTierTodoApp.DataAccess;

namespace Business
{
    public class TaskService
    {
        private readonly TaskRepository _repository;

        public TaskService(TaskRepository repository)
        {
            _repository = repository;
        }

        public List<TaskItem> GetTasks()
        {
            return _repository.GetAll();
        }

        public void AddTask(string title)
        {
            var task = new TaskItem
            {
                Id = _repository.GetAll().Count + 1,
                Title = title,
                IsComplete = false
            };
            _repository.Add(task);
        }

        public void CompleteTask(int id)
        {
            var task = _repository.GetById(id);
            if (task != null)
            {
                task.IsComplete = true;
            }
        }

        public void DeleteTask(int id)
        {
            _repository.Delete(id);
        }
    }
}
