using Store.Domain.Specifications;
using System.Linq.Expressions;

namespace Store.Application.Specifications;

public class SpecificationBuilder<T> : ISpecificationBuilder<T> 
{
    protected readonly Specification<T> Specification;

    public SpecificationBuilder(Specification<T> specification)
    {
        Specification = specification;
    }
    public ISpecificationBuilder<T> Where(Expression<Func<T, bool>> predicate)
    {
        Specification.AddWhere(predicate);
        return this;

    }
    public IOrderSpecificationBuilder<T> OrderBy(Expression<Func<T, object>> orderByExpression)
    {
        Specification.AddOrder(new OrderExpressioinInfo<T> (orderByExpression, OrderType.OrderBy));
        return new OrderSpecificationBuilder<T>(Specification);
    }

    public IOrderSpecificationBuilder<T> OrderByDescending(Expression<Func<T, object>> orderByExpression)
    {
        Specification.AddOrder(new OrderExpressioinInfo<T> (orderByExpression, OrderType.OrderByDescending));
        return new OrderSpecificationBuilder<T>(Specification);
    }
    public IIncludeSpecificationBuilder<T, TProperty> Include<TProperty>(Expression<Func<T, TProperty>> includeExpression)
    {
        var parent = Specification.AddInclude(includeExpression);
        return new IncludeSpecificationBuilder<T, TProperty>(Specification,parent);
    }

    public IIncludeCollectionSpecificationBuilder<T, TElement> Include<TElement>(Expression<Func<T, IEnumerable<TElement>>> includeExpression)
    {
        var parent = Specification.AddInclude(includeExpression);
        return new IncludeCollectionSpecificationBuilder<T, TElement>(Specification, parent);
    }
    public ISpecificationBuilder<T> AsNoTracking()
    {
        Specification.SetNoTracking();
        return this;
    }

    public ISpecificationBuilder<T> AsTracking()
    {
        Specification.SetTracking();
        return this;
    }


    public ISpecificationBuilder<T> Skip(int skip)
    {
       Specification.SetSkip(skip);
        return this;
    }

    public ISpecificationBuilder<T> Take(int take)
    {
        Specification.SetTake(take);
        return this;
    }

}

public class SpecificationBuilder<T,TResult> : ISpecificationBuilder<T, TResult> where T : class
{
    private readonly Specification<T ,TResult> _specification;
    private readonly SpecificationBuilder<T> _builder;

    public SpecificationBuilder(Specification<T, TResult> specification)
    {
        _specification = specification;
        _builder = new SpecificationBuilder<T>(specification);
    }

    public ISpecificationBuilder<T, TResult> Where(Expression<Func<T, bool>> predicate)
    {
        _builder.Where(predicate);
        return this;
    }
    public IOrderSpecificationBuilder<T> OrderBy(Expression<Func<T, object>> orderByExpression)
    {
        _builder.OrderBy(orderByExpression);
        return new OrderSpecificationBuilder<T>(_specification);
    }

    public IOrderSpecificationBuilder<T> OrderByDescending(Expression<Func<T, object>> orderByExpression)
    {
        _builder.OrderByDescending(orderByExpression);
        return new OrderSpecificationBuilder<T>(_specification);
    }

    public ISpecificationBuilder<T, TResult> Skip(int skip)
    {
        _builder.Skip(skip);
        return this;
    }

    public ISpecificationBuilder<T, TResult> Take(int take)
    {
       _builder.Take(take);
        return this;    
    }

    public ISpecificationBuilder<T, TResult> AsNoTraking()
    {
        _builder.AsNoTracking();
        return this;    
    }

    public ISpecificationBuilder<T, TResult> AsTracking()
    {
        _builder.AsTracking();
        return this;    
    }

   
    
    public ISpecificationBuilder<T, TResult> Select(Expression<Func<T, TResult>> selector)
    {
       _specification.SetSelector(selector);
        return this;
    }

    public ISpecificationBuilder<T, TResult> SelectMany(Expression<Func<T, IEnumerable<TResult>>> selector)
    {
        _specification.SetSelectMany(selector);
        return this;
    }


}