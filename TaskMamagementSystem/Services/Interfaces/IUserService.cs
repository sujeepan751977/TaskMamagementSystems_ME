using TaskMamagementSystem.DTOs;
using TaskMamagementSystem.Models;

namespace TaskMamagementSystem.Services.Interfaces
{
    public interface IUserService
    {
        ApiResponse<List<User>> GetAllUsers();

        //Task<ApiResponse<int>> AddUserAsync(CreateUserDto dto);

        //Task<ApiResponse<List<object>>> GetAllUsersAsync();

        //Task<ApiResponse<object>> GetUserByIdAsync(int id);

        //Task<ApiResponse<UserWithTasksDto>> GetUserWithTasksAsync(int id);
    }
}
