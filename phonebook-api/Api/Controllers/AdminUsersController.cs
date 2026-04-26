using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using phonebook_api.Application.DTOs.Users;
using phonebook_api.Application.Services;
using System.Security.Claims;

namespace phonebook_api.Api.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "ADMIN")]
    public class AdminUsersController : ControllerBase
    {
        private readonly UserAdminService _userAdminService;

        public AdminUsersController(UserAdminService userAdminService)
        {
            _userAdminService = userAdminService;
        }

        private long GetCurrentUserId()
        {
            var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!long.TryParse(rawUserId, out var userId))
                throw new UnauthorizedAccessException("Пользователь не авторизован");

            return userId;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userAdminService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var user = await _userAdminService.GetByIdAsync(id);
            return Ok(user);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateUserRequest request)
        {
            var user = await _userAdminService.UpdateUserAsync(id, request, GetCurrentUserId());
            return Ok(user);
        }

        [HttpPut("{id:long}/block")]
        public async Task<IActionResult> Block(long id)
        {
            var user = await _userAdminService.BlockUserAsync(id, GetCurrentUserId());
            return Ok(user);
        }

        [HttpPut("{id:long}/unblock")]
        public async Task<IActionResult> Unblock(long id)
        {
            var user = await _userAdminService.UnblockUserAsync(id);
            return Ok(user);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _userAdminService.DeleteUserAsync(id, GetCurrentUserId());
            return NoContent();
        }
    }
}