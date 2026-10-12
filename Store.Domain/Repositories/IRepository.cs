using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Domain.Reposirories;

public interface IRepository<T> : IReadRepository<T> where T :BaseEntity
{
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}
