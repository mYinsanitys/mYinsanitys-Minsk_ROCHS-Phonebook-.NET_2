namespace phonebook_api.Application.Interfaces
{
    public interface IExcelExportService
    {
        Task<byte[]> ExportContactsAsync(long userId, bool isAdmin);
    }
}