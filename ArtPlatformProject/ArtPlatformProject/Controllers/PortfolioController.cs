using ArtPlatformProject.Data.Data;
using ArtPlatformProject.Data.Entities;
using ArtPlatformProject.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtPlatformProject.Web.Controllers;

public class PortfolioController(ApplicationDbContext database) : Controller
{
    public async Task<IActionResult> Index(string id, CancellationToken cancellationToken)
    {
        var portfolio = await database.Users // need to remove buisness logic from controller and move it to a service layer
            .AsNoTracking()
            .Where(user => user.Id == id)
            .Select(user => new PortfolioViewModel(
                user.DisplayName == "" ? user.UserName ?? "Artist" : user.DisplayName,
                user.Bio,
                user.ProfileImageUrl,
                user.Artworks
                    .Where(artwork => artwork.Visibility == ArtworkVisibility.Public)
                    .OrderByDescending(artwork => artwork.Likes.Count)
                    .ThenByDescending(artwork => artwork.ViewCount)
                    .ThenBy(artwork => artwork.Id)
                    .Select(artwork => new PortfolioArtworkViewModel(
                        artwork.Title, artwork.ImageUrl, artwork.Likes.Count, artwork.ViewCount))
                    .ToList()))
            .SingleOrDefaultAsync(cancellationToken);

        return portfolio is null ? NotFound() : View(portfolio); //custom error pages
    }
}
