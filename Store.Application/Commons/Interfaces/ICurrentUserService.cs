using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Interfaces;

public interface ICurrentUserService
{
    Guid? Id { get; }
    string Email { get; }
    string? DisplayName { get; }

}
