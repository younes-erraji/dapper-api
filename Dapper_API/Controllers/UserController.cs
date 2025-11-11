using Dapper_API.Models;
using Dapper_API.Services;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Dapper_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        IEnumerable<User> users = await _userService.GetUsersAsync();
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(Guid id)
    {
        User? user = await _userService.GetUserAsync(id);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<User>> CreateUser(User user)
    {
        Guid id = await _userService.CreateUserAsync(user);
        return CreatedAtAction(nameof(GetUser), new { id = id }, user);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateUser(User user)
    {
        bool updated = await _userService.UpdateUserAsync(user);
        if (updated == false)
            return BadRequest();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        bool deleted = await _userService.DeleteUserAsync(id);
        if (deleted == false)
            return BadRequest();

        return NoContent();
    }
}
