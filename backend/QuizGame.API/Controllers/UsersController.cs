using Microsoft.AspNetCore.Mvc;
using QuizGame.API.Models;
using QuizGame.API.Services;

namespace QuizGame.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<ActionResult<User>> RegisterUser([FromBody] UserRegistrationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.UserName))
                return BadRequest("UserId and UserName are required");

            var user = await _userService.GetOrCreateUserAsync(request.UserId, request.UserName, request.Email);
            if (user == null)
                return StatusCode(StatusCodes.Status500InternalServerError, "Error creating user");

            return Ok(user);
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<User>> GetUser(string userId)
        {
            var user = await _userService.GetUserAsync(userId);
            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        [HttpGet]
        public async Task<ActionResult<List<User>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPost("{userId}/activity")]
        public async Task<IActionResult> UpdateActivity(string userId)
        {
            await _userService.UpdateLastActivityAsync(userId);
            return Ok(new { message = "Activity updated" });
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            await _userService.DeleteUserAsync(userId);
            return Ok(new { message = "User deleted successfully" });
        }
    }

    public class UserRegistrationRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}
