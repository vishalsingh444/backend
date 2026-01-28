using AddressBook.Application.DTOs;

namespace AddressBook.Application.Interfaces;

public interface IContactService
{
    IEnumerable<ContactDto> GetAll();
    ContactDto? GetById(int id);
    void Add(ContactDto dto);
    void Update(int id, ContactDto dto);
    void Delete(int id);
}