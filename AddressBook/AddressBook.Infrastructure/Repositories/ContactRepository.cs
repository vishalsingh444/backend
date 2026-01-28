using AddressBook.Domain.Entities;
using AddressBook.Infrastructure.Interfaces;
using AddressBook.Infrastructure.Models;
using AddressBook.Infrastructure.Persistence;

namespace AddressBook.Infrastructure.Repositories;

public class ContactRepository : IContactRepository
{
    private readonly PetaPocoDb _db;

    public ContactRepository(PetaPocoDb db)
    {
        _db = db;
    }

    public IEnumerable<Contact> GetAll()
    {
        var records = _db.Fetch<ContactRecord>();
        return records.Select(r => new Contact
        {
            Id = r.Id,
            FirstName = r.FirstName,
            LastName = r.LastName,
            Email = r.Email,
            PhoneNumber = r.PhoneNumber
        });
    }

    public Contact? GetById(int id)
    {
        var r = _db.SingleOrDefault<ContactRecord>("WHERE Id = @0", id);
        if (r == null) return null;

        return new Contact
        {
            Id = r.Id,
            FirstName = r.FirstName,
            LastName = r.LastName,
            Email = r.Email,
            PhoneNumber = r.PhoneNumber
        };
    }

    public void Insert(Contact contact)
    {
        _db.Insert(new ContactRecord
        {
            FirstName = contact.FirstName,
            LastName = contact.LastName,
            Email = contact.Email,
            PhoneNumber = contact.PhoneNumber
        });
    }

    public void Update(Contact contact)
    {
        _db.Update(new ContactRecord
        {
            Id = contact.Id,
            FirstName = contact.FirstName,
            LastName = contact.LastName,
            Email = contact.Email,
            PhoneNumber = contact.PhoneNumber
        });
    }

    public void Delete(int id)
    {
        _db.Delete<ContactRecord>(id);
    }
}
