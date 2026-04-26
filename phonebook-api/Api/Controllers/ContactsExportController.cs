using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using phonebook_api.Application.Interfaces;
using System.Security.Claims;

namespace phonebook_api.Api.Controllers
{
    [ApiController]
    [Route("api/contacts/export")]
    [Authorize(Roles = "USER,ADMIN")]
    public class ContactsExportController : ControllerBase
    {
        private readonly IExcelExportService _excelExportService;

        public ContactsExportController(IExcelExportService excelExportService)
        {
            _excelExportService = excelExportService;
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

        [HttpGet("excel")]
        public async Task<IActionResult> ExportToExcel()
        {
            var fileBytes = await _excelExportService.ExportContactsAsync(
                GetCurrentUserId(),
                IsAdmin()
            );

            var fileName = $"contacts_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }
    }
}