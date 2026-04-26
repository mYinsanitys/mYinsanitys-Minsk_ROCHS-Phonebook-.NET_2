using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using phonebook_api.Application.DTOs.Phones;
using phonebook_api.Application.Services;
using System.Security.Claims;

namespace phonebook_api.Api.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize(Roles = "USER,ADMIN")]
    public class PhonesController : ControllerBase
    {
        private readonly PhoneService _phoneService;

        public PhonesController(PhoneService phoneService)
        {
            _phoneService = phoneService;
        }

        private long GetCurrentUserId()
        {
            var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!long.TryParse(rawUserId, out var userId))
            {
                throw new UnauthorizedAccessException("Пользователь не авторизован");
            }

            return userId;
        }

        private bool IsAdmin()
        {
            return User.IsInRole("ADMIN");
        }

        [HttpGet("contacts/{contactId:long}/phones")]
        public async Task<IActionResult> GetByContact(long contactId)
        {
            var phones = await _phoneService.GetByContactIdAsync(
                contactId,
                GetCurrentUserId(),
                IsAdmin()
            );

            return Ok(phones);
        }

        [HttpPost("contacts/{contactId:long}/phones")]
        public async Task<IActionResult> Create(long contactId, [FromBody] CreatePhoneRequest request)
        {
            var created = await _phoneService.CreateAsync(
                contactId,
                request,
                GetCurrentUserId(),
                IsAdmin()
            );

            return Ok(created);
        }

        [HttpPut("phones/{phoneId:long}")]
        public async Task<IActionResult> Update(long phoneId, [FromBody] UpdatePhoneRequest request)
        {
            var updated = await _phoneService.UpdateAsync(
                phoneId,
                request,
                GetCurrentUserId(),
                IsAdmin()
            );

            return Ok(updated);
        }

        [HttpDelete("phones/{phoneId:long}")]
        public async Task<IActionResult> Delete(long phoneId)
        {
            await _phoneService.DeleteAsync(
                phoneId,
                GetCurrentUserId(),
                IsAdmin()
            );

            return NoContent();
        }
    }
}