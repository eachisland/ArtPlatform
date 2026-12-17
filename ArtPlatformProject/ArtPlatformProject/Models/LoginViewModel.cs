using System.ComponentModel.DataAnnotations;

namespace ArtPlatformProject.Web.Models;

public class LoginViewModel
{
    [Required, StringLength(256), Display(Name = "Email or username")]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}
