using Microsoft.EntityFrameworkCore;
using RecipeSharingPlatform.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Rejestracja kontrolerów API oraz zmiana enumów na tekst (zamiast liczb) w JSON
builder.Services.AddControllers()
    .AddJsonOptions(option => {
        option.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Rejestracja kontekstu bazy danych (EF Core + SQLite) w kontenerze DI
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
