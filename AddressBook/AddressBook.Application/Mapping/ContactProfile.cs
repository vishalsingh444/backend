using AutoMapper;
using AddressBook.Domain.Entities;
using AddressBook.Application.DTOs;

namespace AddressBook.Application.Mapping;

public class ContactProfile : Profile
{
    public ContactProfile()
    {
        CreateMap<Contact, ContactDto>()
            .ForMember(
                dest => dest.FullName,
                opt => opt.MapFrom(src =>
                    (src.FirstName + " " + src.LastName).Trim()
                )
            );

        CreateMap<ContactDto, Contact>()
            .AfterMap((src, dest) =>
            {
                if (string.IsNullOrWhiteSpace(src.FullName))
                    return;

                var parts = src.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                dest.FirstName = parts[0];
                dest.LastName = parts.Length > 1
                    ? string.Join(" ", parts.Skip(1))
                    : "";
            });
    }
}