using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Store.Domain.Specifications;

public record OrderExpressioinInfo<T> (Expression<Func<T, object?>> Expression, OrderType OrderType)
{
}

public enum OrderType
{
    OrderBy,
    OrderByDescending,
    ThenBy,
    ThenByDescending
}