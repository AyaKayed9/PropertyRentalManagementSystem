using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyRentalManagementSystem.Application.Features.Users.DTOs;
using PropertyRentalManagementSystem.Application.Features.Users.Interfaces;
using System.Security.Claims;

namespace PropertyRentalManagementSystem.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<UserDto>>> GetAllUsers()
        {
            var users = await _userService.GetAllAsync();

            return Ok(users);
        }

        [HttpGet("{userId}")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<UserDto>> GetUserById(int userId)
        {
            if (userId <= 0) 
            {
                return BadRequest("Invalid User ID.");
            }
            var user = await _userService.GetByIdAsync(userId);

            if (user == null) 
            {
                return NotFound();
            }
          
            return Ok(user);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto dto)
        {
            var user = await _userService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetUserById),
                                   new { id = user.UserId },
                                   user);
        }

        [HttpPut("{userId}")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateUser(int userId, UpdateUserDto dto)
        {
            if (userId <= 0)
            {
                return BadRequest("Invalid User ID.");
            }

            var isUpdated = await _userService.UpdateAsync(userId, dto);

            if (!isUpdated) 
            {
                return NotFound("User not Found");
            }           

            return NoContent();
        }
        [HttpPut("{userId}/status")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateUserStatus(int userId, UpdateUserStatusDto dto)
        {
            if (userId <= 0)
            {
                return BadRequest("Invalid User ID.");
            }

            var isUpdated = await _userService.UpdateStatusAsync(userId, dto);

            if (!isUpdated)
            {
                return NotFound("User not Found");
            }

            return NoContent();
        }

        [HttpPut("me/profile")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateUserProfile(UpdateMyProfileDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId)) 
            {
                return Unauthorized();
            }

            var isUpdated = await _userService.UpdateProfileAsync(userId, dto);

            if (!isUpdated)
            {
                return NotFound("User not found.");
            }

            return NoContent();
        }

        [HttpPut("{userId}/roles")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateUserRoles(int userId, UpdateUserRolesDto dto)
        {
            if (userId <= 0)
            {
                return BadRequest("Invalid User ID.");
            }

            var isUpdated = await _userService.UpdateUserRolesAsync(userId, dto);

            if (!isUpdated)
            {
                return NotFound("User not Found");
            }

            return NoContent();
        }


    }
}
