
using TaskMamagementSystem.Services.Interfaces;
using TaskManagementSystem.Repositories;
using TaskManagementSystem.Services;

using TaskMamagementSystem.Repositories.Interfaces;
using TaskMamagementSystem.Services.Implimentations;

namespace TaskMamagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
           
            

            
            // Add Controllers
            builder.Services.AddControllers();

            

            // Dependency Injection

            // Repositories
            builder.Services.AddScoped<IUserRepositories, UserRepository>();
            builder.Services.AddScoped<ITaskRepositories, TaskRepository>();

            // Services
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ITaskService, TaskService>();





            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            var app = builder.Build();


            app.UseHttpsRedirection();

            app.UseCors("AllowAll");

            app.UseAuthorization();

            app.MapControllers();

          app.Run();
        }
    }
}
