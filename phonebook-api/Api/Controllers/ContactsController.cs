using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using phonebook_api.Application.Common;
using phonebook_api.Application.DTOs.Contacts;
using phonebook_api.Application.Services;
using System.Security.Claims;

namespace phonebook_api.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ContactsController : ControllerBase
    {
        private readonly ContactService _contactService;

        public ContactsController(ContactService contactService)
        {
            _contactService = contactService;
        }

        private long GetCurrentUserId() =>
            long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        private bool IsAdmin() =>
            User.IsInRole("ADMIN");

        // GET /api/contacts
        [HttpGet]
        public async Task<ActionResult<PagedResult<ContactResponse>>> GetPaged(
            [FromQuery] ContactFilterRequest request)
        {
            var userId = GetCurrentUserId();
            var isAdmin = IsAdmin();

            var result = await _contactService.GetPagedAsync(request, userId, isAdmin);
            return Ok(result);
        }

        // GET /api/contacts/{id}
        [HttpGet("{id:long}")]
        public async Task<ActionResult<ContactResponse>> GetById(long id)
        {
            var userId = GetCurrentUserId();
            var isAdmin = IsAdmin();

            var contact = await _contactService.GetByIdAsync(id, userId, isAdmin);
            return Ok(contact);
        }

        // POST /api/contacts
        [HttpPost]
        public async Task<ActionResult<ContactResponse>> Create([FromBody] CreateContactRequest request)
        {
            var userId = GetCurrentUserId();
            var contact = await _contactService.CreateAsync(request, userId);
            return CreatedAtAction(nameof(GetById), new { id = contact.Id }, contact);
        }

        // PUT /api/contacts/{id}
        [HttpPut("{id:long}")]
        public async Task<ActionResult<ContactResponse>> Update(long id, [FromBody] UpdateContactRequest request)
        {
            var userId = GetCurrentUserId();
            var isAdmin = IsAdmin();

            var updated = await _contactService.UpdateAsync(id, request, userId, isAdmin);
            return Ok(updated);
        }

        // DELETE /api/contacts/{id}
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var userId = GetCurrentUserId();
            var isAdmin = IsAdmin();

            await _contactService.DeleteAsync(id, userId, isAdmin);
            return NoContent();
        }
    }
}