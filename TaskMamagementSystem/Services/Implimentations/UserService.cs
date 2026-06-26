using System.Text.RegularExpressions;
using TaskMamagementSystem.DTOs;
using TaskMamagementSystem.Repositories.Interfaces;
using TaskMamagementSystem.Services.Interfaces;
using TaskMamagementSystem.Models;

namespace TaskManagementSystem.Services;

public class UserService : IUserService
{
    private readonly IUserRepositories _userRepository;

    public UserService(IUserRepositories userRepository)
    {
        _userRepository = userRepository;
    }

    public ApiResponse<List<User>> GetAllUsers()
    {
        var users = _userRepository.GetAllUsers();
        return new ApiResponse<List<User>>
        {
            Success = true,
            Message = "Users retrieved successfully",
            Data = users,
            Errors = new List<string>()

        };

    }

    public ApiResponse<User> AddUser(CreateUserDto dto)
    {

        


    }
}