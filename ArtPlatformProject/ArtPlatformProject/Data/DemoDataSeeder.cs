using ArtPlatformProject.Data.Data;
using ArtPlatformProject.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ArtPlatformProject.Web.Data;

public static class DemoDataSeeder
{
    public const string AdminId = "";
    public const string AdminUsername = "";

    private static readonly DemoArtwork[] Artworks =
    [
        new("cliff", "Cliff Walk at Pourville", "Claude Monet", "Painting", "Calm", "#879D79", "b0effb1c-ff23-bbaa-f809-9fd94e31c1a0"),
        new("wave", "The Great Wave", "Katsushika Hokusai", "Print", "Dramatic", "#3A5274", "b3974542-b9b4-7568-fc4b-966738f61d78"),
        new("bedroom", "The Bedroom", "Vincent van Gogh", "Painting", "Warm", "#A9774D", "6644829f-f292-c5c4-a73c-0356a6fdbf0d"),
        new("lilies", "Water Lilies", "Claude Monet", "Painting", "Calm", "#657A83", "3c27b499-af56-f0d5-93b5-a7f2f1ad5813"),
        new("paris", "Paris Street; Rainy Day", "Gustave Caillebotte", "Painting", "Reflective", "#817E70", "f8fd76e9-c396-5678-36ed-6a348c904d27"),
        new("seurat", "A Sunday on La Grande Jatte", "Georges Seurat", "Painting", "Bright", "#80854F", "2d484387-2509-5e8e-2c43-22f9981972eb"),
        new("garden", "The Poet’s Garden", "Vincent van Gogh", "Painting", "Bright", "#A38840", "fa5aaa98-8095-07d6-3b7d-3dfccc518191"),
        new("bath", "The Child’s Bath", "Mary Cassatt", "Painting", "Warm", "#B29078", "3b885ae0-4d46-5fe4-d70a-00474827f02c"),
        new("boats", "The Departure of the Boats, Étretat", "Claude Monet", "Painting", "Reflective", "#707F7F", "6ca224d1-c3dc-a223-a127-0492301a2ebb"),
        new("portrait", "Self-Portrait", "Vincent van Gogh", "Painting", "Reflective", "#476C71", "47c5bcb8-62ef-e5d7-55e7-f5121f409a30")
    ];

    public static async Task SeedAsync(IServiceProvider services, string? password)
    {
        await using var scope = services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        string[] defaultRoles = [ApplicationRoles.User, ApplicationRoles.Author];

        await using var transaction = await database.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        foreach (var role in defaultRoles.Append(ApplicationRoles.Administrator))
        {
            if (!await roles.RoleExistsAsync(role))
            {
                EnsureSucceeded(await roles.CreateAsync(new IdentityRole(role)));
            }
        }

        var administrator = await users.FindByIdAsync(AdminId);
        if (administrator is null)
        {
            administrator = new ApplicationUser
            {
                Id = AdminId,
                UserName = AdminUsername,
                Email = "",
                DisplayName = "Local Admin"
            };
            administrator.PasswordHash = users.PasswordHasher.HashPassword(administrator, "admin");
            EnsureSucceeded(await users.CreateAsync(administrator));
        }

        if (!await users.IsInRoleAsync(administrator, ApplicationRoles.Administrator))
        {
            EnsureSucceeded(await users.AddToRoleAsync(administrator, ApplicationRoles.Administrator));
        }

        var categories = await database.Categories.OrderBy(category => category.Id).ToListAsync();
        var moods = await database.Moods.OrderBy(mood => mood.Id).ToListAsync();
        var featuredAt = DateTime.UtcNow;

        for (var index = 0; index < Artworks.Length; index++)
        {
            var sample = Artworks[index];
            var accountId = $"demo-gallery-{sample.Key}";
            var email = $"gallery.{sample.Key}@example.test";
            var user = await users.FindByIdAsync(accountId);
            if (user is null)
            {
                user = new ApplicationUser
                {
                    Id = accountId,
                    UserName = email,
                    Email = email,
                    DisplayName = $"{sample.Artist} Collection",
                    Bio = "Demo portfolio featuring a public-domain work from the Art Institute of Chicago."
                };
                EnsureSucceeded(await users.CreateAsync(user));
            }

            if (!string.IsNullOrWhiteSpace(password) && !await users.HasPasswordAsync(user))
            {
                EnsureSucceeded(await users.AddPasswordAsync(user, password));
            }

            foreach (var role in defaultRoles)
            {
                if (!await users.IsInRoleAsync(user, role))
                {
                    EnsureSucceeded(await users.AddToRoleAsync(user, role));
                }
            }

            var imageUrl = $"https://www.artic.edu/iiif/2/{sample.ImageId}/full/843,/0/default.jpg";
            if (await database.Artworks.AnyAsync(artwork =>
                artwork.AuthorId == accountId && artwork.ImageUrl == imageUrl))
            {
                continue;
            }

            var category = categories.Find(entry => entry.Name.Equals(sample.Category, StringComparison.OrdinalIgnoreCase));
            if (category is null)
            {
                category = new Category { Name = sample.Category };
                categories.Add(category);
            }

            var mood = moods.Find(entry => entry.Name.Equals(sample.Mood, StringComparison.OrdinalIgnoreCase));
            if (mood is null)
            {
                mood = new Mood { Name = sample.Mood };
                moods.Add(mood);
            }

            database.Artworks.Add(new Artwork
            {
                AuthorId = accountId,
                Category = category,
                Mood = mood,
                Title = sample.Title,
                Description = $"By {sample.Artist}. Public-domain image from the Art Institute of Chicago.",
                DominantColor = sample.Color,
                ImageUrl = imageUrl,
                Visibility = ArtworkVisibility.Public,
                CreatedAt = featuredAt.AddMinutes(-index)
            });
        }

        await database.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }
    }

    private record DemoArtwork(
        string Key, string Title, string Artist, string Category, string Mood, string Color, string ImageId);
}
