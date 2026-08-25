using BusinessLayerPerfume;
using DataLayerPerfume.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PerfumeStore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            return Ok(await _userService.GetAll());
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            if (id < 1)
                return BadRequest($"Not accepted id = {id}");

            var user = await _userService.GetById(id);
            if (user == null)
                return NotFound($"User with id = {id} not found");

            return Ok(user);
        }

        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserDto>> Register([FromBody] RegisterRequest request)
        {
            if (request == null)
                return BadRequest("Not accepted data");

            var user = await _userService.Register(request.FullName, request.Email, request.PhoneNumber, request.Password);
            if (user == null)
                return BadRequest("Failed to register — check your data or email might already be used");

            return Ok(user);
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserDto>> Login([FromBody] LoginRequest request)
        {
            if (request == null)
                return BadRequest("Not accepted data");

            var user = await _userService.Login(request.Email, request.Password);
            if (user == null)
                return Unauthorized("Invalid email or password");

            return Ok(user);
        }

        [HttpPut("{id:int}/profile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserDto>> UpdateProfile(int id, [FromBody] UpdateProfileRequest request)
        {
            var user = await _userService.UpdateProfile(id, request.FullName, request.PhoneNumber);
            if (user == null)
                return BadRequest($"Failed to update profile for user id = {id}");

            return Ok(user);
        }

        [HttpPut("{id:int}/change-password")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> ChangePassword(int id, [FromBody] ChangePasswordRequest request)
        {
            if(request == null)
                return BadRequest("Failed to change password — check your current password");

            var result = await _userService.ChangePassword(id, request.CurrentPassword, request.NewPassword);
            if (!result)
                return BadRequest("Failed to change password — check your current password");

            return Ok("Password changed successfully");
        }
    }

    public class RegisterRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Password { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UpdateProfileRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
    }

    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
