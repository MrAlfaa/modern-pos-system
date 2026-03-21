using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using ModernPosSystem.Helpers;
using ModernPosSystem.Models;
using ModernPosSystem.Repositories;
using ModernPosSystem.ViewModels;

namespace ModernPosSystem.Services;

public class AuthService(
    IRepository<SystemUser> userRepository,
    IPasswordHasher<SystemUser> passwordHasher) : IAuthService
{
    public async Task<ServiceResult<SystemUser>> AuthenticateAsync(string username, string password)
    {
        var user = await userRepository.GetFirstOrDefaultAsync(x => x.Username.ToLower() == username.ToLower() && x.IsActive);
        if (user is null)
        {
            return ServiceResult<SystemUser>.Failure("Invalid username or password.");
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return ServiceResult<SystemUser>.Failure("Invalid username or password.");
        }

        user.LastLoginAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = user.Username;
        await userRepository.UpdateAsync(user);

        return ServiceResult<SystemUser>.Success(user);
    }

    public async Task SignInAsync(HttpContext context, SystemUser user, bool rememberMe)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Username),
            new("FullName", user.FullName),
            new("RoleId", user.RoleId),
            new(ClaimTypes.Role, user.RoleName),
            new(ClaimTypes.Email, user.Email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await context.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            });
    }

    public async Task SignOutAsync(HttpContext context) =>
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
}

public class PermissionService(
    IRepository<AppForm> formRepository,
    IRepository<RoleFormPermission> permissionRepository) : IPermissionService
{
    public async Task<bool> HasAccessAsync(string roleId, string formKey)
    {
        if (string.IsNullOrWhiteSpace(roleId))
        {
            return false;
        }

        var permission = await permissionRepository.GetFirstOrDefaultAsync(x => x.RoleId == roleId && x.FormKey == formKey && x.IsActive);
        return permission?.CanAccess ?? false;
    }

    public async Task<List<SidebarMenuItemViewModel>> GetSidebarMenuAsync(string roleId, string currentPath)
    {
        var forms = await formRepository.GetAllAsync(x => x.IsActive);
        var permissions = await permissionRepository.GetAllAsync(x => x.RoleId == roleId && x.CanAccess && x.IsActive);
        var allowedKeys = permissions.Select(x => x.FormKey).ToHashSet(StringComparer.OrdinalIgnoreCase);

        return forms
            .Where(x => allowedKeys.Contains(x.Key))
            .OrderBy(x => x.SortOrder)
            .Select(x => new SidebarMenuItemViewModel
            {
                Key = x.Key,
                Name = x.Name,
                Icon = x.Icon,
                Route = x.Route,
                IsActive = currentPath.StartsWith(x.Route, StringComparison.OrdinalIgnoreCase)
            })
            .ToList();
    }
}
