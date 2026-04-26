using Microsoft.EntityFrameworkCore;
using phonebook_api.Application.Interfaces;
using phonebook_api.Domain.Entities;
using phonebook_api.Infrastructure.Data;

namespace phonebook_api.Infrastructure.Repositories
{
    public class PhoneTypeRepository : IPhoneTypeRepository
    {
        private readonly AppDbContext _context;

        public PhoneTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PhoneType>> GetAllAsync()
        {
            return await _context.PhoneTypes.ToListAsync();
        }

        public async Task<PhoneType?> GetByIdAsync(long id)
        {
            return await _context.PhoneTypes
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}