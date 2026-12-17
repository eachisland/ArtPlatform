using ArtPlatformProject.Data.Data;
using ArtPlatformProject.Data.Entities;
using ArtPlatformProject.Web.Data;
using ArtPlatformProject.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ArtPlatformProject.Web.Controllers;

[AutoValidateAntiforgeryToken]
public class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ApplicationDbContext database,
    IWebHostEnvironment environment,
    ILogger<AccountController> logger) : Controller
{
    private const string RegistrationUnavailable = "We couldn't create your account. Please try again later.";

    [HttpGet, AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterViewModel());
    }

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Register(RegisterViewModel input, CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var email = input.Email.Trim();
        var newUser = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = input.DisplayName.Trim()
        };

        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
        var createResult = await userManager.CreateAsync(newUser, input.Password);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(input);
        }

        IdentityResult roleResult;
        try
        {
            roleResult = await userManager.AddToRolesAsync(newUser, [ApplicationRoles.User, ApplicationRoles.Author]);
        }
        catch (InvalidOperationException exception)
        {
            logger.LogError(exception, "Could not assign default registration roles");
            ModelState.AddModelError(string.Empty, RegistrationUnavailable);
            return View(input);
        }

        if (!roleResult.Succeeded)
        {
            logger.LogError("Default role assignment failed for a new account");
            ModelState.AddModelError(string.Empty, RegistrationUnavailable);
            return View(input);
        }

        await transaction.CommitAsync(cancellationToken);
        await signInManager.SignInAsync(newUser, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectAfterLogin(returnUrl);
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel input)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectAfterLogin(input.ReturnUrl);
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var login = input.Email.Trim();
        var user = login.Equals(DemoDataSeeder.AdminUsername, StringComparison.OrdinalIgnoreCase)
            ? await userManager.FindByIdAsync(DemoDataSeeder.AdminId)
            : await userManager.FindByEmailAsync(login);

        if (user?.Id == DemoDataSeeder.AdminId && !environment.IsDevelopment())
        {
            user = null;
        }
        var signInResult = user is null
            ? null
            : await signInManager.PasswordSignInAsync(
                user, input.Password, isPersistent: false, lockoutOnFailure: true);

        if (signInResult?.Succeeded == true)
        {
            return RedirectAfterLogin(input.ReturnUrl);
        }

        ModelState.AddModelError(string.Empty, "Couldn't sign in. Check your login and password or try again later.");
        return View(input);
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private IActionResult RedirectAfterLogin(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
}
