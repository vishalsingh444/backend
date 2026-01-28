

IF NOT EXISTS (
    SELECT * FROM sys.tables WHERE name = 'Contacts'
)
BEGIN
    CREATE TABLE Contacts (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(200) NOT NULL,
        PhoneNumber NVARCHAR(20) NOT NULL
    );
END;