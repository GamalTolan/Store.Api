using System.Linq.Expressions;
using System.Xml.Linq;

namespace Store.Application.Specifications;

public class IncludeSpecificationBuilder<T, TProperty>
    : SpecificationBuilder<T>, IIncludeSpecificationBuilder<T, TProperty>
    
{
    private readonly LambdaExpression _parent;
    internal IncludeSpecificationBuilder(Specification<T> specification, LambdaExpression parent)
        : base(specification)
    {
        _parent = parent;
    }
    public IIncludeSpecificationBuilder<T, TNext> ThenInclude<TNext>(Expression<Func<TProperty, TNext>> includeExpression) 
    {
        Specification.AddThenInclude(includeExpression, _parent);
        return new IncludeSpecificationBuilder<T, TNext>(Specification, includeExpression);
    }
}
public class IncludeCollectionSpecificationBuilder<T, TElement>
    : SpecificationBuilder<T>, IIncludeCollectionSpecificationBuilder<T, TElement>

{
    private readonly LambdaExpression _parent;
    internal IncludeCollectionSpecificationBuilder(Specification<T> specification, LambdaExpression parent)
        : base(specification)
    {
        _parent = parent;
    }

    public IIncludeSpecificationBuilder<T, TNext> ThenInclude<TNext>(Expression<Func<TElement, TNext>> includeExpression)
    {
       Specification.AddThenInclude(includeExpression, _parent);
        return new IncludeSpecificationBuilder<T, TNext>(Specification, includeExpression);
    }
}

