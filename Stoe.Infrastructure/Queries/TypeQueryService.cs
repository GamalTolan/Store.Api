using Mapster;
using Microsoft.EntityFrameworkCore;
using Store.Application.Types;
using Store.Application.Types.Dtos;
using Store.Infrastructure.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Infrastructure.Queries;

public class TypeQueryService(StoreDbContext context) : ITypeQueryService
{
    public async Task<IReadOnlyList<GetAllTypesResponse>> GetAllAsync(CancellationToken ct)
    {
        return await context.Types.AsNoTracking().ProjectToType<GetAllTypesResponse>().ToListAsync(ct);
    }
}
