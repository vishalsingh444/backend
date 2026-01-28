using AddressBook.Application.DTOs;
using AddressBook.Application.Interfaces;
using AddressBook.Domain.Entities;
using AddressBook.Infrastructure.Interfaces;

namespace AddressBook.Application.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _repo;

    public ContactService(IContactRepository repo)
    {
        _repo = repo;
    }

    public IEnumerable<ContactDto> GetAll()
    {
        var contacts = _repo.GetAll();

        return contacts.Select(c => new ContactDto
        {
            Id = c.Id,
            FullName = $"{c.FirstName} {c.LastName}",
            Email = c.Email,
            PhoneNumber = c.PhoneNumber
        });
    }

    public ContactDto? GetById(int id)
    {
        var c = _repo.GetById(id);
        if (c == null) return null;

        return new ContactDto
        {
            Id = c.Id,
            FullName = $"{c.FirstName} {c.LastName}",
            Email = c.Email,
            PhoneNumber = c.PhoneNumber
        };
    }

    public void Add(ContactDto dto)
    {
        var names = dto.FullName.Split(' ');

        _repo.Insert(new Contact
        {
            FirstName = names[0],
            LastName = names.Length > 1 ? names[1] : "",
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber
        });
    }

    public void Update(int id, ContactDto dto)
    {
        var contact = _repo.GetById(id);
        if (contact == null) return;

        contact.Email = dto.Email;
        contact.PhoneNumber = dto.PhoneNumber;

        _repo.Update(contact);
    }

    public void Delete(int id)
        => _repo.Delete(id);
}
