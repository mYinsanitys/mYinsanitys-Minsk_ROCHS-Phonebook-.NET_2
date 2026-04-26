using phonebook_api.Domain.Entities;

namespace phonebook_api.Application.Interfaces
{
    public interface IPhoneTypeRepository
    {
        Task<List<PhoneType>> GetAllAsync();
        Task<PhoneType?> GetByIdAsync(long id);
    }
}