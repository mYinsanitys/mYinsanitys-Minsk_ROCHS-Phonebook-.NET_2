using phonebook_api.Application.Common;
using phonebook_api.Domain.Entities;

namespace phonebook_api.Application.Interfaces
{
    public interface IPhoneRepository
    {
        Task<List<Phone>> GetByContactIdAsync(long contactId);
        Task<Phone> CreateAsync(Phone phone);
        Task<Phone?> UpdateAsync(Phone phone);
        Task<bool> DeleteAsync(long id);
        Task<Phone?> GetByIdAsync(long phoneId);

        // Для пагинации и фильтрации
        Task<PagedResult<Phone>> GetPagedByContactAsync(
            long contactId,
            string? search,
            int pageNumber,
            int pageSize
        );
    }
}