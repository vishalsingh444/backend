using AddressBook.Domain.Entities;

namespace AddressBook.Infrastructure.Interfaces;

public interface IContactRepository
{
    IEnumerable<Contact> GetAll();
    Contact? GetById(int id);
    void Insert(Contact contact);
    void Update(Contact contact);
    void Delete(int id);
}