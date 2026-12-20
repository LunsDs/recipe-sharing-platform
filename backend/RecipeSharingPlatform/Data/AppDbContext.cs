using Microsoft.EntityFrameworkCore;
using RecipeSharingPlatform.Entities.Models;

namespace RecipeSharingPlatform.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<User> Users { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<FavoriteRecipe> FavoriteRecipes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.Property(u => u.Username).HasMaxLength(30);
            entity.Property(u => u.Email).HasMaxLength(255);
            entity.Property(u => u.AvatarUrl).HasMaxLength(500);
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.HasIndex(r => r.AuthorId);
            entity.HasIndex(r => r.CreatedAt);
            entity.HasIndex(r => r.Category);
            entity.HasIndex(r => r.Difficulty);

            entity.Property(r => r.Title).HasMaxLength(120);
            entity.Property(r => r.ImageUrl).HasMaxLength(500);
            entity.Property(r => r.Category).HasConversion<string>().HasMaxLength(50);
            entity.Property(r => r.Difficulty).HasConversion<string>().HasMaxLength(20);
            entity.Property(r => r.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

        });

        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.HasIndex(i => i.Name);

            entity.Property(i => i.Name).HasMaxLength(100);
            entity.Property(i => i.Unit).HasMaxLength(30);

        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasIndex(c => new { c.RecipeId, c.CreatedAt });

            entity.Property(c => c.Content).HasMaxLength(500);
            entity.Property(c => c.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<FavoriteRecipe>(entity =>
        {
            entity.HasKey(f => new { f.UserId, f.RecipeId });

            entity.Property(f => f.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

    }

}
