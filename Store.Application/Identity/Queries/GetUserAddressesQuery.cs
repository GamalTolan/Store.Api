using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;

namespace Store.Application.Identity.Queries;

public class GetUserAddressesQuery : IQuery<Result<IReadOnlyList<UserAddressResponse>>>
{
}
