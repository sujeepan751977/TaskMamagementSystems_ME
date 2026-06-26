using TaskMamagementSystem.DTOs;
using TaskMamagementSystem.Models;


namespace TaskMamagementSystem.Repositories.Interfaces
{
    public interface IUserRepositories
    {
        List<User> GetAllUsers();
        int AddUser(User user);



        //Task<int> AddUserAsync(User user);

        //Task<List<User>> GetAllUsersAsync();

        //Task<User?> GetUserByIdAsync(int id);

        //Task<User?> GetUserByEmailAsync(string email);

        //Task<bool> UserExistsAsync(int id);

        //Task<UserWithTasksDto?> GetUserWithTasksAsync(int id);

    }
}
