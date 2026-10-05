using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;

namespace Store.Domain.Specifications;

public interface ISpecification<T> 
{
    IReadOnlyList<Expression<Func<T, bool>>> WhereExpression { get; }
    IReadOnlyList<Expression<Func<T, object>>> Includes { get; }
    IReadOnlyList<IncludeExpressionInfo> IncludeExpressions { get; }
    IReadOnlyList<OrderExpressioinInfo<T>> OrderExpressions { get; }

    int? Skip { get; }
    int? Take { get; }
    bool IsPagingEnabled { get; }
    bool IsTrackingEnabled { get; }

}

public interface ISpecification<T, TResult> : ISpecification<T> where T : class
{
    Expression<Func<T, TResult>>? Selector { get; }
    Expression<Func<T, IEnumerable<TResult>>>? SelectorMany { get; }

}
