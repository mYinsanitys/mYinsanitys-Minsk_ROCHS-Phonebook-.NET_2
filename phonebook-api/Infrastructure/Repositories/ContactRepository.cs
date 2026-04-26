using Microsoft.EntityFrameworkCore;
using phonebook_api.Application.Interfaces;
using phonebook_api.Application.Common;
using phonebook_api.Domain.Entities;
using phonebook_api.Infrastructure.Data;

namespace phonebook_api.Infrastructure.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _context;

        public ContactRepository(AppDbContext context) => _context = context;

        public IQueryable<Contact> Query() =>
            _context.Contacts.Include(c => c.Phones).ThenInclude(p => p.PhoneType)
                             .Include(c => c.Owner)
                             .AsQueryable();

        public async Task<PagedResult<Contact>> GetPagedAsync(long? ownerId, string? search, int pageNumber, int pageSize)
        {
            var query = Query();

            if (ownerId.HasValue)
                query = query.Where(c => c.OwnerId == ownerId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    EF.Functions.Like(c.FirstName, $"%{search}%") ||
                    EF.Functions.Like(c.LastName, $"%{search}%") ||
                    EF.Functions.Like(c.MiddleName ?? "", $"%{search}%") ||
                    EF.Functions.Like(c.Email ?? "", $"%{search}%") ||
                    c.Phones.Any(p => EF.Functions.Like(p.Number, $"%{search}%"))
                );
            }

            var totalCount = await query.CountAsync();
            var items = await query.OrderBy(c => c.Id)
                                   .Skip((pageNumber - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();

            return new PagedResult<Contact>(items, pageNumber, pageSize, totalCount);
        }

        public async Task<List<Contact>> GetAllAsync(long? ownerId = null)
        {
            var query = Query();
            if (ownerId.HasValue)
                query = query.Where(c => c.OwnerId == ownerId.Value);
            return await query
             .OrderBy(c => c.Id)
             .ToListAsync();
        }

        public async Task<Contact?> GetByIdAsync(long id)
        {
            return await Query().FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Contact> CreateAsync(Contact contact)
        {
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
            return contact;
        }

        public async Task<Contact?> UpdateAsync(Contact contact)
        {
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();
            return contact;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return false;
            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}