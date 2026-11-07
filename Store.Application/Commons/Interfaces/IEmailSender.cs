using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Interfaces
{
    public interface IEmailSender
    {
        Task<Result> SendAsync(string to, string subject, string body, CancellationToken ct = default);
    }
}
