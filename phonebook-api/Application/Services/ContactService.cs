using AutoMapper;
using phonebook_api.Application.Common;
using phonebook_api.Application.DTOs.Contacts;
using phonebook_api.Application.Exceptions;
using phonebook_api.Application.Interfaces;
using phonebook_api.Domain.Entities;

namespace phonebook_api.Application.Services
{
    public class ContactService
    {
        private readonly IContactRepository _contactRepo;
        private readonly IMapper _mapper;

        public ContactService(IContactRepository contactRepo, IMapper mapper)
        {
            _contactRepo = contactRepo;
            _mapper = mapper;
        }

        public async Task<PagedResult<ContactResponse>> GetPagedAsync(ContactFilterRequest request, long userId, bool isAdmin)
        {
            int pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
            int pageSize = request.PageSize < 1 ? 10 : request.PageSize;
            if (pageSize > 100) pageSize = 100;

            long? ownerId = isAdmin ? null : userId;

            var result = await _contactRepo.GetPagedAsync(ownerId, request.Search, pageNumber, pageSize);
            var items = _mapper.Map<List<ContactResponse>>(result.Items);
            return new PagedResult<ContactResponse>(items, result.PageNumber, result.PageSize, result.TotalCount);
        }

        public async Task<List<ContactResponse>> GetAllAsync(long userId, bool isAdmin)
        {
            var contacts = isAdmin
                ? await _contactRepo.GetAllAsync()
                : await _contactRepo.GetAllAsync(userId);

            return _mapper.Map<List<ContactResponse>>(contacts);
        }

        public async Task<ContactResponse> GetByIdAsync(long id, long userId, bool isAdmin)
        {
            var contact = await _contactRepo.GetByIdAsync(id);
            if (contact == null) throw new NotFoundException("Контакт не найден");
            EnsureCanAccess(contact, userId, isAdmin);
            return _mapper.Map<ContactResponse>(contact);
        }

        public async Task<ContactResponse> CreateAsync(CreateContactRequest request, long userId)
        {
            var contact = _mapper.Map<Contact>(request);
            contact.OwnerId = userId;
            var created = await _contactRepo.CreateAsync(contact);
            return _mapper.Map<ContactResponse>(created);
        }

        public async Task<ContactResponse> UpdateAsync(long id, UpdateContactRequest request, long userId, bool isAdmin)
        {
            var contact = await _contactRepo.GetByIdAsync(id);
            if (contact == null) throw new NotFoundException("Контакт не найден");
            EnsureCanAccess(contact, userId, isAdmin);
            _mapper.Map(request, contact);
            var updated = await _contactRepo.UpdateAsync(contact);
            return _mapper.Map<ContactResponse>(updated);
        }

        public async Task DeleteAsync(long id, long userId, bool isAdmin)
        {
            var contact = await _contactRepo.GetByIdAsync(id);
            if (contact == null) throw new NotFoundException("Контакт не найден");
            EnsureCanAccess(contact, userId, isAdmin);
            var deleted = await _contactRepo.DeleteAsync(id);
            if (!deleted) throw new NotFoundException("Контакт не найден");
        }

        private static void EnsureCanAccess(Contact contact, long userId, bool isAdmin)
        {
            if (isAdmin) return;
            if (contact.OwnerId != userId)
                throw new ForbiddenException("У вас нет доступа к этому контакту");
        }
    }
}
/*using AutoMapper;
using Microsoft.EntityFrameworkCore;
using phonebook_api.Application.DTOs.Contacts;
using phonebook_api.Domain.Entities;
using phonebook_api.Infrastructure.Data;

namespace phonebook_api.Application.Services
{
    public class ContactService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ContactService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ContactResponse>> GetAllAsync()
        {
            var contacts = await _context.Contacts.ToListAsync();
            return _mapper.Map<List<ContactResponse>>(contacts);
        }

        public async Task<ContactResponse?> GetByIdAsync(long id)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            return contact == null ? null : _mapper.Map<ContactResponse>(contact);
        }

        public async Task<ContactResponse> CreateAsync(CreateContactRequest request)
        {
            var contact = _mapper.Map<Contact>(request);

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            return _mapper.Map<ContactResponse>(contact);
        }

        public async Task<ContactResponse?> UpdateAsync(long id, UpdateContactRequest request)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null)
                return null;

            _mapper.Map(request, contact);

            await _context.SaveChangesAsync();

            return _mapper.Map<ContactResponse>(contact);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null)
                return false;

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
/*
/*
 * ручной

        private readonly AppDbContext _context;

        public ContactService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ContactResponse>> GetAllAsync()
        {
            return await _context.Contacts
                .Select(c => new ContactResponse
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    MiddleName = c.MiddleName,
                    LastName = c.LastName,
                    Email = c.Email
                })
                .ToListAsync();
        }

        public async Task<ContactResponse?> GetByIdAsync(long id)
        {
            return await _context.Contacts
                .Where(c => c.Id == id)
                .Select(c => new ContactResponse
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    MiddleName = c.MiddleName,
                    LastName = c.LastName,
                    Email = c.Email
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ContactResponse> CreateAsync(CreateContactRequest request)
        {
            var contact = new Contact
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Email = request.Email
            };

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            return new ContactResponse
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                MiddleName = contact.MiddleName,
                LastName = contact.LastName,
                Email = contact.Email
            };
        }

        public async Task<ContactResponse?> UpdateAsync(long id, UpdateContactRequest request)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null) return null;

            contact.FirstName = request.FirstName;
            contact.MiddleName = request.MiddleName;
            contact.LastName = request.LastName;
            contact.Email = request.Email;

            await _context.SaveChangesAsync();

            return new ContactResponse
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                MiddleName = contact.MiddleName,
                LastName = contact.LastName,
                Email = contact.Email
            };
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null) return false;

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return true;
        }

*/