using System.ComponentModel.DataAnnotations;

namespace ArtPlatformProject.Web.Models;

public class RegisterViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "Display name")]
    public string DisplayName { get; set; } = "";

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [Required, StringLength(128), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(Password))]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}
