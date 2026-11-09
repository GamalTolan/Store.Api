using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Commands
{
   public sealed record ConfirmEmailCommand(
    string Email,
    string Code) : ICommand<Result>;
}
