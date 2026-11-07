using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Queries
{
    public class GetCurrentUserQuery :IQuery<Result<UserProfileResponse>>
    {
    }
}
