using AddressBook.Application.DTOs;
using AddressBook.Application.Interfaces;
using AddressBook.Domain.Entities;
using AddressBook.Infrastructure.Interfaces;
using AutoMapper;

namespace AddressBook.Application.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _repo;
    private readonly IMapper _mapper;

    public ContactService(IContactRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public IEnumerable<ContactDto> GetAll()
    {
        var contacts = _repo.GetAll();
        return _mapper.Map<IEnumerable<ContactDto>>(contacts);
    }

    public ContactDto? GetById(int id)
    {
        var contact = _repo.GetById(id);
        return contact == null ? null : _mapper.Map<ContactDto>(contact);
    }

    public void Add(ContactDto dto)
    {
        var contact = _mapper.Map<Contact>(dto);
        _repo.Insert(contact);
    }

    public void Update(int id, ContactDto dto)
    {
        var contact = _repo.GetById(id);
        if (contact == null) return;

        _mapper.Map(dto, contact);
        _repo.Update(contact);
    }

    public void Delete(int id)
        => _repo.Delete(id);
}