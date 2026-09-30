using Store.Application.Types.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Types;

public interface ITypeQueryService
{
    Task<IReadOnlyList<GetAllTypesResponse>> GetAllAsync(CancellationToken ct = default);
}
