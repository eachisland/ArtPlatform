using System.ComponentModel.DataAnnotations;

namespace ArtPlatformProject.Web.Models;

public class AdminUserViewModel
{
    [Required, StringLength(100), Display(Name = "Display name")]
    public string DisplayName { get; set; } = "";

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [DataType(DataType.Password), StringLength(128)]
    public string? Password { get; set; }
}

public record AdminUserRow(string Id, string DisplayName, string? Email, bool IsAdministrator);
