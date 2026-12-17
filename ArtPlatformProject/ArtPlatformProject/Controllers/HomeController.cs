using ArtPlatformProject.Web.Models;
using Microsoft.AspNetCore.Mvc;
using ArtPlatformProject.Data.Data;
using ArtPlatformProject.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ArtPlatformProject.Web.Controllers
{
    public class HomeController(ApplicationDbContext database) : Controller
    {
        public async Task<IActionResult> Index(string? search, int? categoryId, CancellationToken cancellationToken)
        {
            var searchTerm = search?.Trim() ?? "";
            var artworks = database.Artworks.AsNoTracking()
                .Where(artwork => artwork.Visibility == ArtworkVisibility.Public);

            if (categoryId.HasValue)
            {
                artworks = artworks.Where(artwork => artwork.CategoryId == categoryId.Value);
            }

            if (searchTerm.Length > 0)
            {
                artworks = artworks.Where(artwork =>
                    artwork.Title.Contains(searchTerm) ||
                    artwork.Author.DisplayName.Contains(searchTerm) ||
                    artwork.Mood.Name.Contains(searchTerm));
            }

            var categories = await database.Categories.AsNoTracking()
                .OrderBy(category => category.Name)
                .Select(category => new GalleryCategory(category.Id, category.Name))
                .ToListAsync(cancellationToken);

            var results = await artworks
                .OrderByDescending(artwork => artwork.CreatedAt)
                .ThenByDescending(artwork => artwork.Id)
                .Take(24)
                .Select(artwork => new GalleryArtwork(
                    artwork.Title, artwork.ImageUrl, artwork.AuthorId,
                    artwork.Author.DisplayName == "" ? "Artist" : artwork.Author.DisplayName,
                    artwork.Category.Name))
                .ToListAsync(cancellationToken);

            return View(new GalleryViewModel(searchTerm, categoryId, categories, results));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
