using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using phonebook_api.Application.Services;

namespace phonebook_api.Api.Controllers
{
    [ApiController]
    [Route("api/phone-types")]
    [Authorize(Roles = "USER,ADMIN")]
    public class PhoneTypesController : ControllerBase
    {
        private readonly PhoneService _phoneService;

        public PhoneTypesController(PhoneService phoneService)
        {
            _phoneService = phoneService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var types = await _phoneService.GetPhoneTypesAsync();
            return Ok(types);
        }
    }
}