using PetaPoco;

namespace AddressBook.Infrastructure.Persistence;

public class PetaPocoDb : Database
{
    public PetaPocoDb(string connectionString)
        : base(connectionString, "Microsoft.Data.SqlClient")
    {
    }
}
