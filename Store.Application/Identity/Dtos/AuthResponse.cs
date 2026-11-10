using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Dtos;

public sealed record AuthResponse(
    Guid UserId,
    string Email,
    string? DisplayName,
    string AccessToken,
    DateTime ExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc);