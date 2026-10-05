using Store.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Store.Application.Specifications;

public class OrderSpecificationBuilder<T> : SpecificationBuilder<T> ,IOrderSpecificationBuilder<T>
{
    public OrderSpecificationBuilder(Specification<T> specification )
        : base(specification)
    {
        
    }
    public IOrderSpecificationBuilder<T> ThenBy(Expression<Func<T, object>> orderByExpression)
    {
       Specification.AddOrder(new OrderExpressioinInfo<T>(orderByExpression,OrderType.ThenBy));
        return this;
    }

    public IOrderSpecificationBuilder<T> ThenByDescending(Expression<Func<T, object>> orderByExpression)
    {
        Specification.AddOrder(new OrderExpressioinInfo<T>(orderByExpression, OrderType.ThenByDescending));
        return this;
    }
}
