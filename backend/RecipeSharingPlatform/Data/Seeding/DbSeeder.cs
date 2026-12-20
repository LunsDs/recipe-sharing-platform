using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeSharingPlatform.Entities.Enums;
using RecipeSharingPlatform.Entities.Models;


namespace RecipeSharingPlatform.Data.Seeding;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, IPasswordHasher<User> passwordHasher)
    {
        // Robi Update-databese przed wstawieniem danych by baza danych była aktualna wzgledem migracji
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync())
        {
            return;
        }

        // Tworzenie przykładowych użytkowników w bazie danych
        var michalM = new User
        {
            Username = "Michał_kucharz",
            Email = "michalm@example.com",
            Bio = "Lubię szybkie śniadania i kuchnię włoską.",
            AvatarUrl = "/images/avatars/michalm.jpg",
            CreatedAt = DateTime.UtcNow.AddDays(-20)
        };
        michalM.PasswordHash = passwordHasher.HashPassword(michalM, "Haslo123!");

        var michalP = new User
        {
            Username = "Michał_pączek",
            Email = "michalp@example.com",
            Bio = "Kocham robić pączki.",
            AvatarUrl = null,
            CreatedAt = DateTime.UtcNow.AddDays(-15)
        };
        michalP.PasswordHash = passwordHasher.HashPassword(michalP, "Haslo123!");

        var maciekC = new User
        {
            Username = "Maciek_c",
            Email = "maciekc@example.com",
            Bio = "Uwielbiam tureckie potrawy",
            AvatarUrl = "/images/avatars/maciekc.jpg",
            CreatedAt = DateTime.UtcNow.AddDays(-10)
        };
        maciekC.PasswordHash = passwordHasher.HashPassword(maciekC, "Haslo123!");

        // Tworzenie przykładowych przepisów i składników w bazie danych
        var nalesniki = new Recipe
        {
            Author = michalM,
            Title = "Klasyczne naleśniki z serem",
            Description = "Cienkie, elastyczne naleśniki z delikatnym twarogiem waniliowym.",
            ImageUrl = "/images/recipes/nalesnik.jpg",
            Category = RecipeCategory.Breakfast,
            Difficulty = RecipeDifficulty.Easy,
            PrepTimeMinutes = 25,
            Servings = 4,
            CreatedAt = DateTime.UtcNow.AddDays(-10),
            Steps =
            [
                "Wymieszaj mąkę, mleko, jajka i szczyptę soli na gładkie ciasto.",
                "Rozgrzej patelnię z odrobiną oleju i usmaż cienkie naleśniki z obu stron.",
                "Wymieszaj twaróg z cukrem waniliowym i posmaruj każdy naleśnik.",
                "Złóż w trójkąty i podawaj na ciepło."
            ],
            Ingredients =
            [
                new Ingredient { Name = "Mąka pszenna", Amount = 200, Unit = "g" },
                new Ingredient { Name = "Mleko", Amount = 350, Unit = "ml" },
                new Ingredient { Name = "Jajka", Amount = 2, Unit = "szt." },
                new Ingredient { Name = "Twaróg półtłusty", Amount = 250, Unit = "g" }
            ]
        };

        var carbonara = new Recipe
        {
            Author = michalM,
            Title = "Spaghetti Carbonara",
            Description = "Tradycyjny włoski makaron bez śmietany — z żółtkami, pecorino i guanciale.",
            ImageUrl = "/images/recipes/carbonara.jpg",
            Category = RecipeCategory.Lunch,
            Difficulty = RecipeDifficulty.Medium,
            PrepTimeMinutes = 20,
            Servings = 2,
            CreatedAt = DateTime.UtcNow.AddDays(-7),
            Steps =
            [
                "Ugotuj makaron spaghetti al dente w osolonej wodzie i zachowaj pół szklanki wody z gotowania.",
                "Podsmaż pokrojony boczek lub guanciale na suchej patelni na chrupko.",
                "Wymieszaj w misce żółtka ze startym serem i świeżo zmielonym pieprzem.",
                "Zdejmij patelnię z ognia, wrzuć makaron, dodaj masę jajeczną i odrobinę wody z makaronu, szybko mieszając."
            ],
            Ingredients =
            [
                new Ingredient { Name = "Makaron spaghetti", Amount = 200, Unit = "g" },
                new Ingredient { Name = "Guanciale lub boczek", Amount = 120, Unit = "g" },
                new Ingredient { Name = "Żółtka jaj", Amount = 3, Unit = "szt." },
                new Ingredient { Name = "Ser pecorino lub parmezan", Amount = 60, Unit = "g" }
            ]
        };

        var menemen = new Recipe
        {
            Author = maciekC,
            Title = "Turecki Menemen z pomidorami i fetą",
            Description = "Aromatyczna turecka kolacja z jednej patelni — jajka duszone w przyprawionych pomidorach i papryce.",
            ImageUrl = null,
            Category = RecipeCategory.Dinner,
            Difficulty = RecipeDifficulty.Easy,
            PrepTimeMinutes = 15,
            Servings = 2,
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            Steps =
            [
                "Podsmaż na oliwie posiekaną zieloną paprykę i cebulę.",
                "Dodaj pokrojone pomidory, płatki chili i kmin rzymski, duś około 8 minut.",
                "Wbij jajka na patelnię i delikatnie mieszaj, aż białka się zetną, a całość pozostanie kremowa.",
                "Posyp pokruszoną fetą i podawaj ze świeżą pitą lub chlebem."
            ],
            Ingredients =
            [
                new Ingredient { Name = "Pomidory krojone", Amount = 400, Unit = "g" },
                new Ingredient { Name = "Jajka", Amount = 4, Unit = "szt." },
                new Ingredient { Name = "Zielona papryka", Amount = 1, Unit = "szt." },
                new Ingredient { Name = "Ser feta", Amount = 80, Unit = "g" }
            ]
        };

        var paczki = new Recipe
        {
            Author = michalP,
            Title = "Domowe pączki z konfiturą różaną",
            Description = "Puszyste, drożdżowe pączki z wyraźną jasną obwódką i słodkim nadzieniem z róży.",
            ImageUrl = "/images/recipes/paczek.png",
            Category = RecipeCategory.Dessert,
            Difficulty = RecipeDifficulty.Hard,
            PrepTimeMinutes = 60,
            Servings = 12,
            CreatedAt = DateTime.UtcNow.AddDays(-3),
            Steps =
            [
                "Przygotuj rozczyn z drożdży, ciepłego mleka i łyżki cukru, odstaw na 15 minut.",
                "Wyrób elastyczne ciasto z mąki, żółtek, masła i rozczynu, następnie odstaw do wyrośnięcia na godzinę.",
                "Uformuj kulki, nałóż konfiturę różaną do środka i ponownie zostaw do napuszenia.",
                "Smaż w oleju rozgrzanym do 175°C po ok. 2 minuty z każdej strony, a po ostygnięciu oprósz cukrem pudrem."
            ],
            Ingredients =
            [
                new Ingredient { Name = "Mąka pszenna", Amount = 500, Unit = "g" },
                new Ingredient { Name = "Mleko", Amount = 250, Unit = "ml" },
                new Ingredient { Name = "Żółtka jaj", Amount = 4, Unit = "szt." },
                new Ingredient { Name = "Drożdże świeże", Amount = 30, Unit = "g" },
                new Ingredient { Name = "Konfitura z róży", Amount = 150, Unit = "g" }
            ]
        };

        var bruschetta = new Recipe
        {
            Author = michalM,
            Title = "Chrupiąca bruschetta z pomidorami",
            Description = "Szybka włoska przekąska na grzance z bagietki z bazylią i oliwą.",
            ImageUrl = "/images/recipes/bruschetta.jpg",
            Category = RecipeCategory.Snack,
            Difficulty = RecipeDifficulty.Easy,
            PrepTimeMinutes = 10,
            Servings = 4,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            Steps =
            [
                "Pokrój bagietkę w kromki i podpiecz na złoto w piekarniku lub tosterze.",
                "Natrzyj ciepłe grzanki przekrojonym ząbkiem czosnku.",
                "Wymieszaj drobno pokrojone pomidory z oliwą, solą i posiekaną bazylią.",
                "Nałóż pomidory na grzanki tuż przed podaniem."
            ],
            Ingredients =
            [
                new Ingredient { Name = "Bagietka", Amount = 1, Unit = "szt." },
                new Ingredient { Name = "Pomidory", Amount = 300, Unit = "g" },
                new Ingredient { Name = "Oliwa z oliwek", Amount = 2, Unit = "łyżki" },
                new Ingredient { Name = "Czosnek", Amount = 1, Unit = "ząbek" }
            ]
        };

        // Tworzenie przykładowych komentarzy w bazie danych
        var com1 = new Comment
        {
            Recipe = nalesniki,
            Author = michalP,
            Content = "Wyszły idealnie cienkie, robię je co niedzielę!",
            CreatedAt = DateTime.UtcNow.AddDays(-8)
        };

        var com2 = new Comment
        {
            Recipe = paczki,
            Author = michalM,
            Content = "Najlepsze pączki jakie jadłem, z różą smakują obłędnie.",
            CreatedAt = DateTime.UtcNow.AddDays(-2)
        };

        var com3 = new Comment
        {
            Recipe = menemen,
            Author = michalM,
            Content = "Super szybka kolacja po zajęciach, świetne przyprawy!",
            CreatedAt = DateTime.UtcNow.AddDays(-4)
        };

        // Tworzenie przykładowych polubień przepisów w bazie danych
        var fav1 = new FavoriteRecipe { User = michalM, Recipe = paczki, CreatedAt = DateTime.UtcNow.AddDays(-2) };
        var fav2 = new FavoriteRecipe { User = michalP, Recipe = nalesniki, CreatedAt = DateTime.UtcNow.AddDays(-8) };
        var fav3 = new FavoriteRecipe { User = maciekC, Recipe = carbonara, CreatedAt = DateTime.UtcNow.AddDays(-6) };
        var fav4 = new FavoriteRecipe { User = maciekC, Recipe = paczki, CreatedAt = DateTime.UtcNow.AddDays(-1) };

        // Dodanie danych do kontekstu (na razie tylko w pamięci, jeszcze bez zapisu do bazy)
        context.Users.AddRange(michalM, michalP, maciekC);
        context.Recipes.AddRange(nalesniki, carbonara, menemen, paczki, bruschetta);
        context.Comments.AddRange(com1, com2, com3);
        context.FavoriteRecipes.AddRange(fav1, fav2, fav3, fav4);

        // Zapis wszystkich zmian do bazy danych 
        await context.SaveChangesAsync();
    }
}