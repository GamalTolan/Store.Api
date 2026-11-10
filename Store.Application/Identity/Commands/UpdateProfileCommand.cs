using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Store.Application.Identity.Commands
{
    public sealed record UpdateProfileCommand(Guid UserId , string Email , string DisplayName) : ICommand<Result<UserProfileResponse>>
    {
    }
}
