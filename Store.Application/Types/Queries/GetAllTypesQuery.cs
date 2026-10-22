using Store.Application.Messaging;
using Store.Application.Types.Dtos;
using Store.Application.Types.Specifications;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Types.Queries;

public class GetAllTypesQuery() : IQuery<Result<IReadOnlyList<GetAllTypesResponse>>>
{
    
}
