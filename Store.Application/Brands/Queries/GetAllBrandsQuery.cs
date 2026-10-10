using Store.Application.Brands.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;

namespace Store.Application.Brands.Queries;

public class GetAllBrandsQuery() : IQuery<Result<IReadOnlyList<GetAllBrandsResponce>>>
{

}
