using TaskMamagementSystem.DTOs;
using TaskMamagementSystem.Models;
using TaskMamagementSystem.Repositories.Interfaces;
using TaskMamagementSystem.Services.Interfaces;
using TaskMamagementSystem.Repositories;

namespace TaskMamagementSystem.Services.Implimentations
{

    public class TaskService : ITaskService
    {

        private readonly ITaskRepositories _taskRepositories;
        private readonly IUserRepositories _userRepositories;


        private readonly List<string> _validStatuses = new()
    {
        "Todo",
        "In Progress",
        "Done"
    };

        public TaskService(ITaskRepositories taskRepository, IUserRepositories userRepository)
        {
            _taskRepositories = taskRepository;
            _userRepositories = userRepository;
        }

    }
}

