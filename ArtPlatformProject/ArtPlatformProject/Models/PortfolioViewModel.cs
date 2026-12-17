namespace ArtPlatformProject.Web.Models;

public record PortfolioViewModel(
    string DisplayName,
    string? Bio,
    string? ProfileImageUrl,
    List<PortfolioArtworkViewModel> Artworks);

public record PortfolioArtworkViewModel(string Title, string ImageUrl, int Likes, int Views);
