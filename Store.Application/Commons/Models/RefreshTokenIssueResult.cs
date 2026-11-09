using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Models;

public sealed record RefreshTokenIssueResult(
    Guid UserId,
    string Token,
    DateTimeOffset ExpiresAtUtc);
