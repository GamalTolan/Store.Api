using Store.Application.Commons.Models;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Interfaces;

public interface IIdentityService
{
    Task<Result<AuthUserSnapshot>> CreateUserAsync(
        string email,
        string password,
        string? displayName,
        CancellationToken ct = default);

    Task<Result<AuthUserSnapshot>> ValidateCredentialAsync(
        string email,
        string password,
        CancellationToken ct = default);
    Task<Result<AuthUserSnapshot>> GetUserByEmailAsync(
        string email,
        CancellationToken ct = default);

    Task<Result<AuthUserSnapshot>> GetUserByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<AuthUserSnapshot>>UpdateProfileAsync(Guid id , string? displayName,CancellationToken ct = default);

    Task<Result> ConfirmEmailAsync(string email,CancellationToken cancellationToken = default);
    Task<bool> IsEmailConfarmed(string email, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetRoleAsync(Guid id, CancellationToken ct = default);
}
