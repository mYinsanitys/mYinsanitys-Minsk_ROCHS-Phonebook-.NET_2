using phonebook_api.Application.Common;
using phonebook_api.Domain.Entities;

namespace phonebook_api.Application.Interfaces
{
    public interface IContactRepository
    {
        Task<PagedResult<Contact>> GetPagedAsync(long? ownerId, string? search, int pageNumber, int pageSize);
        Task<List<Contact>> GetAllAsync(long? ownerId = null);
        Task<Contact?> GetByIdAsync(long id);
        Task<Contact> CreateAsync(Contact contact);
        Task<Contact?> UpdateAsync(Contact contact);
        Task<bool> DeleteAsync(long id);

        IQueryable<Contact> Query(); // для фильтрации по телефону и ФИО
    }
}