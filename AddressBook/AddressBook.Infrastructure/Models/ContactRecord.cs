using PetaPoco;

namespace AddressBook.Infrastructure.Models;

[TableName("Contacts")]
[PrimaryKey("Id", AutoIncrement = true)]
public class ContactRecord
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
}
