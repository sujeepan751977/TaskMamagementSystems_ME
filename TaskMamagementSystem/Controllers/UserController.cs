using Microsoft.AspNetCore.Mvc;
using TaskMamagementSystem.DTOs;
using TaskMamagementSystem.Services.Interfaces;


namespace TaskManagementSystem.Controllers;

[Route("api/users")]
[ApiController]
public class UserController : ControllerBase
{
    public readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public IActionResult GetAllUsers()
    {
        var response = _userService.GetAllUsers();
        if (response.Success)
        {
            return Ok(response);
        }
        else
        {
            return BadRequest(response);
        }
    }


}