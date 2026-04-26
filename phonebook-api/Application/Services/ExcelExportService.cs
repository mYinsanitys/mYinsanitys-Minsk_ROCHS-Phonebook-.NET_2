using OfficeOpenXml;
using OfficeOpenXml.Style;
using phonebook_api.Application.Interfaces;
using phonebook_api.Domain.Entities;

namespace phonebook_api.Infrastructure.Services
{
    public class ExcelExportService : IExcelExportService
    {
        private readonly IContactRepository _contactRepository;

        public ExcelExportService(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public async Task<byte[]> ExportContactsAsync(long userId, bool isAdmin)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Phonebook project");

            var contacts = isAdmin
                ? await _contactRepository.GetAllAsync()
                : await _contactRepository.GetAllAsync(userId);

            using var package = new ExcelPackage();

            var worksheet = package.Workbook.Worksheets.Add("Contacts");

            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Фамилия";
            worksheet.Cells[1, 3].Value = "Имя";
            worksheet.Cells[1, 4].Value = "Отчество";
            worksheet.Cells[1, 5].Value = "Email";
            worksheet.Cells[1, 6].Value = "Телефоны";
            worksheet.Cells[1, 7].Value = "Владелец";

            using (var headerRange = worksheet.Cells[1, 1, 1, 7])
            {
                headerRange.Style.Font.Bold = true;
                headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            var row = 2;

            foreach (var contact in contacts)
            {
                worksheet.Cells[row, 1].Value = contact.Id;
                worksheet.Cells[row, 2].Value = contact.LastName;
                worksheet.Cells[row, 3].Value = contact.FirstName;
                worksheet.Cells[row, 4].Value = contact.MiddleName ?? "";
                worksheet.Cells[row, 5].Value = contact.Email ?? "";
                worksheet.Cells[row, 6].Value = BuildPhonesText(contact);
                worksheet.Cells[row, 7].Value = contact.Owner?.Username ?? "";

                row++;
            }

            worksheet.Cells.AutoFitColumns();

            return await package.GetAsByteArrayAsync();
        }

        private static string BuildPhonesText(Contact contact)
        {
            if (contact.Phones == null || contact.Phones.Count == 0)
            {
                return "";
            }

            return string.Join("; ", contact.Phones.Select(phone =>
            {
                var typeName = phone.PhoneType?.Name ?? "UNKNOWN";
                return $"{phone.Number} ({typeName})";
            }));
        }
    }
}