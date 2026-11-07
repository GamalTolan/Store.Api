using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Interfaces
{
    public interface IEmailVerificationCodeStore
    {
        Task SaveCodeAsync(string email, string code, CancellationToken ct = default);
        Task<bool> ValidateAndConsumeAsync(string email, string code, CancellationToken ct = default);
        Task RemoveCodeAsync(string email, CancellationToken ct = default);
    }
}
