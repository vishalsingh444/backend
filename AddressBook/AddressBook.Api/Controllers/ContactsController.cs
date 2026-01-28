using AddressBook.Application.DTOs;
using AddressBook.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AddressBook.Api.Controllers;

[ApiController]
[Route("api/contacts")]
public class ContactsController : ControllerBase
{
    private readonly IContactService _service;

    public ContactsController(IContactService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
        => Ok(_service.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
        => Ok(_service.GetById(id));

    [HttpPost]
    public IActionResult Create([FromBody] ContactDto dto)
    {
        _service.Add(dto);
        return CreatedAtAction(nameof(GetAll), null);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] ContactDto dto)
    {
        var existing = _service.GetById(id);
        if (existing == null)
            return NotFound();

        _service.Update(id, dto);
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = _service.GetById(id);
        if (existing == null)
            return NotFound();

        _service.Delete(id);
        return NoContent(); 
    }
}
