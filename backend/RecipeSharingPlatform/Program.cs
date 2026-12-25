using Microsoft.EntityFrameworkCore;
using RecipeSharingPlatform.Data;
using RecipeSharingPlatform.Data.Seeding;
using System.Text.Json.Serialization;
using RecipeSharingPlatform.Entities.Models;
using Microsoft.AspNetCore.Identity;
using RecipeSharingPlatform.Services.Interfaces;
using RecipeSharingPlatform.Services.Implementations;
using RecipeSharingPlatform.Middleware;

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

// Rejestracja hashera haseł - intefejs IPasswordHasher implementowany przez klasę PasswordHasher
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Rejestracja serwisu — interfejs IRecipeService implementowany przez klasę RecipeService
builder.Services.AddScoped<IRecipeService, RecipeService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Jednorazowy scope przy starcie aplikacji (scope zawsze sie tworzy przy żądaniu HTTP tutaj musi je stworzyć sami na start aplikacji) — ręcznie pobieramy z DI bazę i hasher, żeby odpalić seeding (using sprząta je z pamięci po zakończeniu)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
    await DbSeeder.SeedAsync(dbContext, passwordHasher);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
// Użycie własnego middlewara do przechwytywania wyrzuconych (throw) błedów aplikacji (Exceptions) i zamieniania ich na HTTP response z JSON-em w środku którego znajdują się status, wiadomość oraz opcjonalne pozostałe errory.
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

// Udostepnianie plików z folderu wwwroot
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
