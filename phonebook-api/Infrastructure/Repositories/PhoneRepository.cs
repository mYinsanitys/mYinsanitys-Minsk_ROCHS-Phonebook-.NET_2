using Microsoft.EntityFrameworkCore;
using phonebook_api.Application.Common;
using phonebook_api.Application.Interfaces;
using phonebook_api.Domain.Entities;
using phonebook_api.Infrastructure.Data;

namespace phonebook_api.Infrastructure.Repositories
{
    public class PhoneRepository : IPhoneRepository
    {
        private readonly AppDbContext _context;

        public PhoneRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Phone>> GetByContactIdAsync(long contactId) =>
            await _context.Phones.Include(p => p.Contact)
                                 .ThenInclude(c => c.Owner)
                                 .Where(p => p.ContactId == contactId)
                                 .ToListAsync();

        public async Task<Phone?> GetByIdAsync(long phoneId) =>
            await _context.Phones.Include(p => p.Contact)
                                 .ThenInclude(c => c.Owner)
                                 .FirstOrDefaultAsync(p => p.Id == phoneId);

        public async Task<Phone> CreateAsync(Phone phone)
        {
            _context.Phones.Add(phone);
            await _context.SaveChangesAsync();
            return phone;
        }

        public async Task<Phone?> UpdateAsync(Phone phone)
        {
            _context.Phones.Update(phone);
            await _context.SaveChangesAsync();
            return phone;
        }

        public async Task<bool> DeleteAsync(long phoneId)
        {
            var phone = await _context.Phones.FindAsync(phoneId);
            if (phone == null) return false;

            _context.Phones.Remove(phone);
            await _context.SaveChangesAsync();
            return true;
        }

        // Метод для пагинации и фильтрации
        public async Task<PagedResult<Phone>> GetPagedByContactAsync(
            long contactId,
            string? search,
            int pageNumber,
            int pageSize)
        {
            var query = _context.Phones
                                .Include(p => p.Contact)
                                .ThenInclude(c => c.Owner)
                                .Where(p => p.ContactId == contactId)
                                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Number.Contains(search));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Phone>(items, pageNumber, pageSize, totalCount);
        }
    }
}