using Store.Application.Specifications;
using Store.Application.Types.Dtos;
using Store.Domain.Entities;

namespace Store.Application.Types.Specifications;

internal class TypesListSpecification : Specification<ProductType, GetAllTypesResponse>
{
    public TypesListSpecification()
    {
        Query.Select(type=> new GetAllTypesResponse(
            type.Id,
            type.Name
        )).OrderBy(t => t.Name);
    }
}
