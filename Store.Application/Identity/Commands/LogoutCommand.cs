using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Commands
{
    public sealed record LogoutCommand(string RefreshToken) : ICommand<Result>
    {
    }
}
