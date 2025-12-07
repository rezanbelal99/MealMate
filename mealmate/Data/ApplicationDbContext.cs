using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using mealmate.Models;

namespace mealmate.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.ConfigureWarnings(warnings =>
            warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    public DbSet<mealmate.Models.PantryItem> PantryItems { get; set; }
    public DbSet<NutritionGoals> NutritionGoals { get; set; }
    public DbSet<DietaryPreferences> DietaryPreferences { get; set; }
    public DbSet<Allergy> Allergies { get; set; }
    public DbSet<DislikedIngredient> DislikedIngredients { get; set; }
    public DbSet<SavedRecipe> SavedRecipes { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Meal> Meals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure ApplicationUser relationships
        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.NutritionGoals)
            .WithOne(n => n.ApplicationUser)
            .HasForeignKey<NutritionGoals>(n => n.ApplicationUserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.DietaryPreferences)
            .WithOne(d => d.ApplicationUser)
            .HasForeignKey<DietaryPreferences>(d => d.ApplicationUserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Configure DietaryPreferences relationships
        modelBuilder.Entity<DietaryPreferences>()
            .HasMany(d => d.Allergies)
            .WithOne(a => a.DietaryPreferences)
            .HasForeignKey(a => a.DietaryPreferencesId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<DietaryPreferences>()
            .HasMany(d => d.DislikedIngredients)
            .WithOne(di => di.DietaryPreferences)
            .HasForeignKey(di => di.DietaryPreferencesId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Configure DietaryPreferences.Preferences as comma-separated string
        modelBuilder.Entity<DietaryPreferences>()
            .Property(d => d.Preferences)
            .HasConversion(
                v => string.Join(',', v ?? new List<string>()),                         // write
                v => string.IsNullOrEmpty(v) ? new List<string>()                       // read
                    : v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
            );

        
        // Add index on Email for better query performance
        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(u => u.Email);

        // Add unique constraint on SavedRecipe to prevent duplicate saves
        modelBuilder.Entity<SavedRecipe>()
            .HasIndex(sr => new { sr.UserId, sr.SpoonacularRecipeId })
            .IsUnique();
    }
}