using Microsoft.Data.SqlClient;
using TaskMamagementSystem.DTOs;
using TaskMamagementSystem.Models;
using TaskMamagementSystem.Repositories.Interfaces;


namespace TaskManagementSystem.Repositories;

public class UserRepository : IUserRepositories
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration connectionString)
    {
        _connectionString = connectionString.GetConnectionString("ConnectionString");

    }

    public List<User> GetAllUsers()
    {
        var users = new List<User>();
        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var command = new SqlCommand("SELECT * FROM Users", connection);
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    users.Add(new User
                    {
                        UserId = reader.GetInt32(0),
                        UserName = reader.GetString(1),
                        Email = reader.GetString(2),

                    });
                }
            }
        }
        return users;
    }

    public int AddUser(User user)
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        var command = new SqlCommand("INSERT INTO Users (UserName, Email) VALUES (@UserName, @Email); SELECT SCOPE_IDENTITY();", connection);
        

        command.Parameters.AddWithValue("@UserName", user.UserName);
        command.Parameters.AddWithValue("@Email", user.Email);

        return Convert.ToInt32(command.ExecuteScalar());

    }

}