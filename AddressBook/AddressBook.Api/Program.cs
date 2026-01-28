using AddressBook.Application.Interfaces;
using AddressBook.Application.Services;
using AddressBook.Infrastructure.Interfaces;
using AddressBook.Infrastructure.Persistence;
using AddressBook.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

builder.Services.AddScoped<PetaPocoDb>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var conn = config.GetConnectionString("Default");
    return new PetaPocoDb(conn!);
});

builder.Services.AddScoped<IContactRepository, ContactRepository>();
// Swagger (dev only)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IContactService, ContactService>();

builder.Services.AddAutoMapper(typeof(AddressBook.Application.Mapping.ContactProfile).Assembly);

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Map controllers
app.MapControllers();

app.Run();
