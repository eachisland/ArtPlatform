using System.Data;
using ArtPlatformProject.Data.Data;
using ArtPlatformProject.Data.Entities;
using ArtPlatformProject.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtPlatformProject.Web.Controllers;

[Authorize(Roles = ApplicationRoles.Administrator)]
[AutoValidateAntiforgeryToken]
public class AdminUsersController(
    UserManager<ApplicationUser> users,
    ApplicationDbContext database) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var administratorIds = (await users.GetUsersInRoleAsync(ApplicationRoles.Administrator))
            .Select(user => user.Id)
            .ToHashSet();
        var accounts = await users.Users.AsNoTracking()
            .OrderBy(user => user.DisplayName)
            .ThenBy(user => user.Email)
            .Select(user => new { user.Id, user.DisplayName, user.Email })
            .ToListAsync();

        return View(accounts.Select(user => new AdminUserRow(
            user.Id, user.DisplayName, user.Email, administratorIds.Contains(user.Id))).ToList());
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new AdminUserViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(AdminUserViewModel input)
    {
        if (string.IsNullOrWhiteSpace(input.Password))
        {
            ModelState.AddModelError(nameof(input.Password), "Enter a password.");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", input);
        }

        var email = input.Email.Trim();
        var user = new ApplicationUser
        {
            DisplayName = input.DisplayName.Trim(),
            Email = email,
            UserName = email
        };

        await using var transaction = await database.Database.BeginTransactionAsync();
        var result = await users.CreateAsync(user, input.Password!);
        if (result.Succeeded)
        {
            result = await users.AddToRolesAsync(user, [ApplicationRoles.User, ApplicationRoles.Author]);
        }

        if (!result.Succeeded)
        {
            AddErrors(result);
            return View("Form", input);
        }

        await transaction.CommitAsync();
        TempData["AdminUserNotice"] = "Account created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var user = string.IsNullOrWhiteSpace(id) ? null : await users.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (await users.IsInRoleAsync(user, ApplicationRoles.Administrator))
        {
            return Forbid();
        }

        return View("Form", new AdminUserViewModel { DisplayName = user.DisplayName, Email = user.Email ?? "" });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(string id, AdminUserViewModel input)
    {
        var user = string.IsNullOrWhiteSpace(id) ? null : await users.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (await users.IsInRoleAsync(user, ApplicationRoles.Administrator))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", input);
        }

        var email = input.Email.Trim();
        if (user.Email != email)
        {
            if (user.UserName == user.Email)
            {
                user.UserName = email;
            }

            user.Email = email;
            user.EmailConfirmed = false;
        }

        user.DisplayName = input.DisplayName.Trim();
        var result = await users.UpdateAsync(user);
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View("Form", input);
        }

        TempData["AdminUserNotice"] = "Account updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(string id)
    {
        var user = string.IsNullOrWhiteSpace(id) ? null : await users.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (await users.IsInRoleAsync(user, ApplicationRoles.Administrator))
        {
            return Forbid();
        }

        return View(new AdminUserRow(user.Id, user.DisplayName, user.Email, false));
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(string id, CancellationToken cancellationToken)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);
        var user = string.IsNullOrWhiteSpace(id) ? null : await users.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (await users.IsInRoleAsync(user, ApplicationRoles.Administrator))
        {
            return Forbid();
        }

        await database.Follows.Where(follow => follow.FollowerId == id || follow.FollowedId == id)
            .ExecuteDeleteAsync(cancellationToken);
        await database.Likes.Where(like => like.UserId == id).ExecuteDeleteAsync(cancellationToken);
        await database.Comments.Where(comment => comment.UserId == id).ExecuteDeleteAsync(cancellationToken);
        await database.ArtworkViews.Where(view => view.UserId == id)
            .ExecuteUpdateAsync(update => update.SetProperty(view => view.UserId, (string?)null), cancellationToken);
        await database.Conversations.Where(chat => chat.FirstParticipantId == id || chat.SecondParticipantId == id)
            .ExecuteDeleteAsync(cancellationToken);

        var result = await users.DeleteAsync(user);
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View("Delete", new AdminUserRow(user.Id, user.DisplayName, user.Email, false));
        }

        await transaction.CommitAsync(cancellationToken);
        TempData["AdminUserNotice"] = "Account deleted.";
        return RedirectToAction(nameof(Index));
    }

    private void AddErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
