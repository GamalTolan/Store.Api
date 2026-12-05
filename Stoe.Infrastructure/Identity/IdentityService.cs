using Microsoft.AspNetCore.Identity;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Models;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Constans;

namespace Store.Infrastructure.Identity;

public class IdentityService(UserManager<ApplicationUser> userManager) : IIdentityService
{


    public async Task<Result<AuthUserSnapshot>> CreateUserAsync(string email, string password, string? displayName, CancellationToken ct = default)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = displayName,
            EmailConfirmed = false
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e =>
                    e.Code is "DuplicateEmail" or "DuplicateUserName"))
            {
                return Result<AuthUserSnapshot>.Failure(IdentityErrors.EmailAlreadyExists);
            }

            var message = string.Join(" ", result.Errors.Select(e => e.Description));
            return Result<AuthUserSnapshot>.Failure(IdentityErrors.CreateFailed(message));
        }
        await userManager.AddToRoleAsync(user, Roles.User);

        return Result<AuthUserSnapshot>.Success(
            new AuthUserSnapshot(user.Id, user.Email!, user.DisplayName));
    }
    public async Task<IReadOnlyList<string>> GetRoleAsync(Guid id, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null)
            return [];
        var role = await userManager.GetRolesAsync(user);
        return role.ToList();
    }

    public async Task<Result<AuthUserSnapshot>> GetUserByEmailAsync(string email, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return Result<AuthUserSnapshot>.Failure(IdentityErrors.UserNotFound);
        return Result<AuthUserSnapshot>.Success(
            new AuthUserSnapshot(user.Id, user.Email!, user.DisplayName));
    }

    public async Task<Result<AuthUserSnapshot>> GetUserByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null)
            return Result<AuthUserSnapshot>.Failure(IdentityErrors.UserNotFound);

        return Result<AuthUserSnapshot>.Success(
            new AuthUserSnapshot(user.Id, user.Email!, user.DisplayName));
    }



    public async Task<Result<AuthUserSnapshot>> UpdateProfileAsync(Guid id, string? displayName, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null)
            return Result<AuthUserSnapshot>.Failure(IdentityErrors.UserNotFound);
        user.DisplayName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim();
        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var message = string.Join(" ", result.Errors.Select(e => e.Description));
            return Result<AuthUserSnapshot>.Failure(IdentityErrors.CreateFailed(message));
        }

        return Result<AuthUserSnapshot>.Success(
            new AuthUserSnapshot(user.Id, user.Email!, user.DisplayName));


    }

    public async Task<Result<AuthUserSnapshot>> ValidateCredentialAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return Result<AuthUserSnapshot>.Failure(IdentityErrors.InvalidCredentials);

        var isValid = await userManager.CheckPasswordAsync(user, password);
        if (!isValid)
            return Result<AuthUserSnapshot>.Failure(IdentityErrors.InvalidCredentials);

        if (!user.EmailConfirmed)
            return Result<AuthUserSnapshot>.Failure(IdentityErrors.EmailNotConfirmed);

        return Result<AuthUserSnapshot>.Success(
            new AuthUserSnapshot(user.Id, user.Email!, user.DisplayName));
    }
    public async Task<Result> ConfirmEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return Result.Failure(IdentityErrors.UserNotFound);

        if (user.EmailConfirmed)
            return Result.Failure(IdentityErrors.EmailAlreadyConfirmed);

        user.EmailConfirmed = true;
        var result = await userManager.UpdateAsync(user);

        return result.Succeeded
            ? Result.Success()
            : Result.Failure(IdentityErrors.CreateFailed(
                string.Join(" ", result.Errors.Select(e => e.Description))));
    }
    public async Task<bool> IsEmailConfarmed(string email, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        return user?.EmailConfirmed ?? false;
    }
}
