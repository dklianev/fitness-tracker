using FitnessTracker.Models.Entities;
using FitnessTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var items = new List<AdminUserListItemViewModel>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            items.Add(new AdminUserListItemViewModel
            {
                Id = user.Id,
                Email = user.Email ?? user.UserName ?? string.Empty,
                Name = user.FullName,
                Roles = string.Join(", ", roles),
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            });
        }

        return View(items);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);
        return View(new AdminUserEditViewModel
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            Name = user.FullName,
            Role = roles.FirstOrDefault() ?? "User",
            IsActive = user.IsActive,
            Roles = await GetRolesAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, AdminUserEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            model.Roles = await GetRolesAsync();
            return View(model);
        }

        if (!await _roleManager.RoleExistsAsync(model.Role))
        {
            ModelState.AddModelError(nameof(model.Role), "Избраната роля не съществува.");
            model.Roles = await GetRolesAsync();
            return View(model);
        }

        var currentUserId = _userManager.GetUserId(User);
        if (id == currentUserId && (!model.IsActive || model.Role != "Admin"))
        {
            ModelState.AddModelError(string.Empty, "Не можете да премахнете собствената си Admin роля или да деактивирате текущия администраторски профил.");
            model.Roles = await GetRolesAsync();
            return View(model);
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        var rolesChanged = false;
        if (!currentRoles.Contains(model.Role))
        {
            var addResult = await _userManager.AddToRoleAsync(user, model.Role);
            if (!addResult.Succeeded)
            {
                AddIdentityErrors(addResult);
                model.Roles = await GetRolesAsync();
                return View(model);
            }

            rolesChanged = true;
        }

        var rolesToRemove = currentRoles.Where(role => role != model.Role).ToList();
        var removeResult = rolesToRemove.Count == 0
            ? IdentityResult.Success
            : await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
        if (!removeResult.Succeeded)
        {
            AddIdentityErrors(removeResult);
            model.Roles = await GetRolesAsync();
            return View(model);
        }

        if (rolesToRemove.Count > 0)
        {
            rolesChanged = true;
        }

        var activeChanged = user.IsActive != model.IsActive;
        user.IsActive = model.IsActive;
        user.LockoutEnabled = true;
        user.LockoutEnd = model.IsActive ? null : DateTimeOffset.UtcNow.AddYears(100);

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            AddIdentityErrors(updateResult);
            model.Roles = await GetRolesAsync();
            return View(model);
        }

        if (rolesChanged || activeChanged)
        {
            var stampResult = await _userManager.UpdateSecurityStampAsync(user);
            if (!stampResult.Succeeded)
            {
                AddIdentityErrors(stampResult);
                model.Roles = await GetRolesAsync();
                return View(model);
            }
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<List<SelectListItem>> GetRolesAsync()
    {
        return await _roleManager.Roles
            .OrderBy(r => r.Name)
            .Select(r => new SelectListItem(r.Name!, r.Name!))
            .ToListAsync();
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
