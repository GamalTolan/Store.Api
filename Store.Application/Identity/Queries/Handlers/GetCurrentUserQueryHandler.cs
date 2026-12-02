using Store.Application.Commons.Interfaces;
using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Queries.Handlers;

public class GetCurrentUserQueryHandler(IIdentityService identityService, ICurrentUserService currentUserService) 
    : IQueryHandler<GetCurrentUserQuery, Result<UserProfileResponse>>
{
    public async Task<Result<UserProfileResponse>> Handle(GetCurrentUserQuery query, CancellationToken ct = default)
    {
        var userResult = await identityService.GetUserByIdAsync(currentUserService.Id.Value,ct);
        if (userResult.IsFailure)
        {
            return Result<UserProfileResponse>.Failure(userResult.Error);
        }
        var user = userResult.Value;
        return Result<UserProfileResponse>.Success(new UserProfileResponse(user.UserId, user.Email, user.DisplayName));
        
    }
}
