using Store.Application.Specifications;
using Store.Application.Types.Dtos;
using Store.Domain.Entities;

namespace Store.Application.Types.Specifications;

internal class TypesListSpecification : Specification<ProductType, GetAllTypesResponce>
{
    public TypesListSpecification()
    {
        Query.Select(type=> new GetAllTypesResponce(
            type.Id,
            type.Name
        )).OrderBy(t => t.Name);
    }
}
