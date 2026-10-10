using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Domain.Common;

namespace Store.Application.Products.Quries;

public record GetByIdProductQuery(Guid Id) : IQuery<Result<GetByIdProductResponce>>
{

}
