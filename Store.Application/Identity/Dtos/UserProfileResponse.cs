using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Dtos;

public record UserProfileResponse(Guid Id , string Email, string? DisplayName)
{
}
