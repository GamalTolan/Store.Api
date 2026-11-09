using Store.Application.Commons.Models;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Interfaces;

public interface IRefreshTokenService
{
    Task<RefreshTokenIssueResult> IssueAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Result<RefreshTokenIssueResult>> RotateAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task<Result> RevokeAsync(string refreshToken, CancellationToken cancellationToken = default);
}
