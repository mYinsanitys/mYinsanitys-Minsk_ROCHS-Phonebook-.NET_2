using AutoMapper;
using phonebook_api.Application.DTOs.Contacts;
using phonebook_api.Application.DTOs.Phones;
using phonebook_api.Application.DTOs.Users;
using phonebook_api.Domain.Entities;

namespace phonebook_api.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Contact, ContactResponse>()
                .ForMember(dest => dest.OwnerUsername,
                    opt => opt.MapFrom(src => src.Owner != null ? src.Owner.Username : null))
                .ForMember(dest => dest.Phones,
                    opt => opt.MapFrom(src => src.Phones));

            CreateMap<CreateContactRequest, Contact>();
            CreateMap<UpdateContactRequest, Contact>();

            CreateMap<Phone, PhoneResponse>()
                .ForMember(dest => dest.OwnerId,
                    opt => opt.MapFrom(src => src.Contact != null ? src.Contact.OwnerId : 0))
                .ForMember(dest => dest.OwnerUsername,
                    opt => opt.MapFrom(src => src.Contact != null && src.Contact.Owner != null ? src.Contact.Owner.Username : null));

            CreateMap<CreatePhoneRequest, Phone>();
            CreateMap<UpdatePhoneRequest, Phone>();

            CreateMap<User, UserResponse>()
                .ForMember(dest => dest.Role,
                    opt => opt.MapFrom(src => src.Role != null ? src.Role.Name : string.Empty));
        }
    }
}