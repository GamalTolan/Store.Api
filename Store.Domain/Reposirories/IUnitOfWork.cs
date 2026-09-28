using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Domain.Reposirories;

public interface IUnitOfWork
{
    IRepository<T> Repository<T>(T entity) where T : BaseEntity;
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
