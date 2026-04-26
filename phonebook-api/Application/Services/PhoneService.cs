using AutoMapper;
using phonebook_api.Application.Common;
using phonebook_api.Application.DTOs.Phones;
using phonebook_api.Application.Exceptions;
using phonebook_api.Application.Interfaces;
using phonebook_api.Domain.Entities;

namespace phonebook_api.Application.Services
{
    public class PhoneService
    {
        private readonly IPhoneRepository _phoneRepo;
        private readonly IPhoneTypeRepository _phoneTypeRepo;
        private readonly IContactRepository _contactRepo;
        private readonly IMapper _mapper;

        public PhoneService(
            IPhoneRepository phoneRepo,
            IPhoneTypeRepository phoneTypeRepo,
            IContactRepository contactRepo,
            IMapper mapper)
        {
            _phoneRepo = phoneRepo;
            _phoneTypeRepo = phoneTypeRepo;
            _contactRepo = contactRepo;
            _mapper = mapper;
        }

        public async Task<PagedResult<PhoneResponse>> GetPagedByContactAsync(
            long contactId,
            PhoneFilterRequest request,
            long userId,
            bool isAdmin)
        {
            var contact = await _contactRepo.GetByIdAsync(contactId);
            if (contact == null)
                throw new NotFoundException("Контакт не найден");

            if (!isAdmin && contact.OwnerId != userId)
                throw new ForbiddenException("У вас нет доступа к телефонам этого контакта");

            var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
            if (pageSize > 100) pageSize = 100;

            var result = await _phoneRepo.GetPagedByContactAsync(
                contactId,
                request.Search,
                pageNumber,
                pageSize
            );

            var items = _mapper.Map<List<PhoneResponse>>(result.Items);
            return new PagedResult<PhoneResponse>(
                items,
                result.PageNumber,
                result.PageSize,
                result.TotalCount
            );
        }

        public async Task<List<PhoneResponse>> GetByContactIdAsync(
            long contactId,
            long userId,
            bool isAdmin)
        {
            var contact = await _contactRepo.GetByIdAsync(contactId);
            if (contact == null)
                throw new NotFoundException("Контакт не найден");

            EnsureCanAccessContact(contact, userId, isAdmin);

            var phones = await _phoneRepo.GetByContactIdAsync(contactId);
            return _mapper.Map<List<PhoneResponse>>(phones);
        }

        public async Task<PhoneResponse> CreateAsync(
            long contactId,
            CreatePhoneRequest request,
            long userId,
            bool isAdmin)
        {
            var contact = await _contactRepo.GetByIdAsync(contactId);
            if (contact == null)
                throw new NotFoundException("Контакт не найден");

            EnsureCanAccessContact(contact, userId, isAdmin);

            var phoneType = await _phoneTypeRepo.GetByIdAsync(request.PhoneTypeId);
            if (phoneType == null)
                throw new BadRequestException("Тип телефона не найден");

            var phone = _mapper.Map<Phone>(request);
            phone.ContactId = contactId;

            var created = await _phoneRepo.CreateAsync(phone);
            return _mapper.Map<PhoneResponse>(created);
        }

        public async Task<PhoneResponse> UpdateAsync(
            long phoneId,
            UpdatePhoneRequest request,
            long userId,
            bool isAdmin)
        {
            var phone = await _phoneRepo.GetByIdAsync(phoneId);
            if (phone == null)
                throw new NotFoundException("Телефон не найден");

            if (phone.Contact == null)
                throw new NotFoundException("Контакт телефона не найден");

            EnsureCanAccessContact(phone.Contact, userId, isAdmin);

            var phoneType = await _phoneTypeRepo.GetByIdAsync(request.PhoneTypeId);
            if (phoneType == null)
                throw new BadRequestException("Тип телефона не найден");

            _mapper.Map(request, phone);

            var updated = await _phoneRepo.UpdateAsync(phone);
            return _mapper.Map<PhoneResponse>(updated);
        }

        public async Task DeleteAsync(long phoneId, long userId, bool isAdmin)
        {
            var phone = await _phoneRepo.GetByIdAsync(phoneId);
            if (phone == null)
                throw new NotFoundException("Телефон не найден");

            if (phone.Contact == null)
                throw new NotFoundException("Контакт телефона не найден");

            EnsureCanAccessContact(phone.Contact, userId, isAdmin);

            var deleted = await _phoneRepo.DeleteAsync(phoneId);
            if (!deleted)
                throw new NotFoundException("Телефон не найден");
        }

        public async Task<List<PhoneType>> GetPhoneTypesAsync()
        {
            return await _phoneTypeRepo.GetAllAsync();
        }

        private static void EnsureCanAccessContact(Contact contact, long userId, bool isAdmin)
        {
            if (isAdmin) return;
            if (contact.OwnerId != userId)
                throw new ForbiddenException("У вас нет доступа к телефонам этого контакта");
        }
    }
}

/*using AutoMapper;
using Microsoft.EntityFrameworkCore;
using phonebook_api.Application.DTOs.Phones;
using phonebook_api.Domain.Entities;
using phonebook_api.Infrastructure.Data;

namespace phonebook_api.Application.Services
{
    public class PhoneService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public PhoneService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PhoneResponse>> GetByContactIdAsync(long contactId)
        {
            var contactExists = await _context.Contacts.AnyAsync(c => c.Id == contactId);
            if (!contactExists)
                throw new InvalidOperationException("Контакт не найден");

            var phones = await _context.Phones
                .Where(p => p.ContactId == contactId)
                .ToListAsync();

            return _mapper.Map<List<PhoneResponse>>(phones);
        }

        public async Task<PhoneResponse> CreateAsync(long contactId, CreatePhoneRequest request)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == contactId);
            if (contact == null)
                throw new InvalidOperationException("Контакт не найден");

            var phoneTypeExists = await _context.PhoneTypes.AnyAsync(t => t.Id == request.PhoneTypeId);
            if (!phoneTypeExists)
                throw new InvalidOperationException("Тип телефона не найден");

            var phone = _mapper.Map<Phone>(request);
            phone.ContactId = contactId;

            _context.Phones.Add(phone);
            await _context.SaveChangesAsync();

            return _mapper.Map<PhoneResponse>(phone);
        }

        public async Task<PhoneResponse?> UpdateAsync(long phoneId, UpdatePhoneRequest request)
        {
            var phone = await _context.Phones.FirstOrDefaultAsync(p => p.Id == phoneId);
            if (phone == null)
                return null;

            var phoneTypeExists = await _context.PhoneTypes.AnyAsync(t => t.Id == request.PhoneTypeId);
            if (!phoneTypeExists)
                throw new InvalidOperationException("Тип телефона не найден");

            _mapper.Map(request, phone);

            await _context.SaveChangesAsync();

            return _mapper.Map<PhoneResponse>(phone);
        }

        public async Task<bool> DeleteAsync(long phoneId)
        {
            var phone = await _context.Phones.FirstOrDefaultAsync(p => p.Id == phoneId);
            if (phone == null)
                return false;

            _context.Phones.Remove(phone);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<PhoneType>> GetPhoneTypesAsync()
        {
            return await _context.PhoneTypes.ToListAsync();
        }
    }
}/*
/*

        private readonly AppDbContext _context;

        public PhoneService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PhoneResponse>> GetByContactIdAsync(long contactId)
        {
            var contactExists = await _context.Contacts.AnyAsync(c => c.Id == contactId);
            if (!contactExists)
                throw new InvalidOperationException("Контакт не найден");

            return await _context.Phones
                .Where(p => p.ContactId == contactId)
                .Select(p => new PhoneResponse
                {
                    Id = p.Id,
                    Number = p.Number,
                    ContactId = p.ContactId,
                    PhoneTypeId = p.PhoneTypeId
                })
                .ToListAsync();
        }

        public async Task<PhoneResponse> CreateAsync(long contactId, CreatePhoneRequest request)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == contactId);
            if (contact == null)
                throw new InvalidOperationException("Контакт не найден");

            var phoneTypeExists = await _context.PhoneTypes.AnyAsync(t => t.Id == request.PhoneTypeId);
            if (!phoneTypeExists)
                throw new InvalidOperationException("Тип телефона не найден");

            var phone = new Phone
            {
                Number = request.Number,
                ContactId = contactId,
                PhoneTypeId = request.PhoneTypeId
            };

            _context.Phones.Add(phone);
            await _context.SaveChangesAsync();

            return new PhoneResponse
            {
                Id = phone.Id,
                Number = phone.Number,
                ContactId = phone.ContactId,
                PhoneTypeId = phone.PhoneTypeId
            };
        }

        public async Task<PhoneResponse?> UpdateAsync(long phoneId, UpdatePhoneRequest request)
        {
            var phone = await _context.Phones.FirstOrDefaultAsync(p => p.Id == phoneId);
            if (phone == null)
                return null;

            var phoneTypeExists = await _context.PhoneTypes.AnyAsync(t => t.Id == request.PhoneTypeId);
            if (!phoneTypeExists)
                throw new InvalidOperationException("Тип телефона не найден");

            phone.Number = request.Number;
            phone.PhoneTypeId = request.PhoneTypeId;

            await _context.SaveChangesAsync();

            return new PhoneResponse
            {
                Id = phone.Id,
                Number = phone.Number,
                ContactId = phone.ContactId,
                PhoneTypeId = phone.PhoneTypeId
            };
        }

        public async Task<bool> DeleteAsync(long phoneId)
        {
            var phone = await _context.Phones.FirstOrDefaultAsync(p => p.Id == phoneId);
            if (phone == null)
                return false;

            _context.Phones.Remove(phone);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<PhoneType>> GetPhoneTypesAsync()
        {
            return await _context.PhoneTypes.ToListAsync();
        }
 
*/