using Microsoft.AspNetCore.Mvc;
using MiddlewareApiDemo.Models;

namespace MiddlewareApiDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly List<User> _users = new();
    private static int _nextId = 1;
    private readonly ILogger<UsersController> _logger;
    
    public UsersController(ILogger<UsersController> logger)
    {
        _logger = logger;
        
        // Add some sample data if empty
        if (!_users.Any())
        {
            _users.Add(new User { Id = _nextId++, Name = "John Doe", Email = "john@example.com", Password = "password123" });
            _users.Add(new User { Id = _nextId++, Name = "Jane Smith", Email = "jane@example.com", Password = "password456" });
        }
    }
    
    /// <summary>
    /// Get all users
    /// </summary>
    /// <returns>List of all users</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<User>>), StatusCodes.Status200OK)]
    public IActionResult GetAllUsers()
    {
        _logger.LogInformation("Getting all users");
        return Ok(ApiResponse<List<User>>.Ok(_users));
    }
    
    /// <summary>
    /// Get a user by ID
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<User>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public IActionResult GetUserById(int id)
    {
        _logger.LogInformation("Getting user with ID: {Id}", id);
        
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }
        
        return Ok(ApiResponse<User>.Ok(user));
    }
    
    /// <summary>
    /// Create a new user
    /// </summary>
    /// <param name="user">User object</param>
    /// <returns>Created user</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<User>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public IActionResult CreateUser([FromBody] User user)
    {
        _logger.LogInformation("Creating new user: {Name}", user.Name);
        
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.Fail("Invalid user data", "VALIDATION_ERROR"));
        }
        
        user.Id = _nextId++;
        user.CreatedAt = DateTime.UtcNow;
        _users.Add(user);
        
        return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, 
            ApiResponse<User>.Ok(user, "User created successfully"));
    }
    
    /// <summary>
    /// Update an existing user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="updatedUser">Updated user data</param>
    /// <returns>Updated user</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<User>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
    {
        _logger.LogInformation("Updating user with ID: {Id}", id);
        
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }
        
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.Fail("Invalid user data", "VALIDATION_ERROR"));
        }
        
        user.Name = updatedUser.Name;
        user.Email = updatedUser.Email;
        user.Password = updatedUser.Password;
        
        return Ok(ApiResponse<User>.Ok(user, "User updated successfully"));
    }
    
    /// <summary>
    /// Delete a user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>Success message</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public IActionResult DeleteUser(int id)
    {
        _logger.LogInformation("Deleting user with ID: {Id}", id);
        
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }
        
        _users.Remove(user);
        
        return Ok(ApiResponse<object>.Ok(null, "User deleted successfully"));
    }
}
