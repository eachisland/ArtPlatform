namespace ArtPlatformProject.Web.Models;

public record GalleryViewModel(
    string Search, int? CategoryId, List<GalleryCategory> Categories, List<GalleryArtwork> Artworks);

public record GalleryCategory(int Id, string Name);

public record GalleryArtwork(string Title, string ImageUrl, string AuthorId, string Artist, string Category);
