using Store.Application.Specifications;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Store.Application.Specifications;

public interface ISpecificationBuilder<T>
{
    ISpecificationBuilder<T>Where(Expression<Func<T, bool>> predicate);

    IIncludeSpecificationBuilder<T, TProperty> Include<TProperty>(Expression<Func<T, TProperty>> includeExpression);
    IIncludeCollectionSpecificationBuilder<T, TElement> Include<TElement>(Expression<Func<T, IEnumerable<TElement>>> includeExpression);
    ISpecificationBuilder<T> Skip(int skip);
    ISpecificationBuilder<T> Take(int take);

    ISpecificationBuilder<T>AsNoTracking();
    ISpecificationBuilder<T> AsTracking();
    IOrderSpecificationBuilder<T> OrderBy(Expression<Func<T, object>> orderByExpression);
    IOrderSpecificationBuilder<T> OrderByDescending(Expression<Func<T, object>> orderByExpression);
}

public interface ISpecificationBuilder<T, TResult>
{
    ISpecificationBuilder<T, TResult> Where(Expression<Func<T, bool>> predicate);
    ISpecificationBuilder<T ,TResult> Skip(int skip);
    ISpecificationBuilder<T, TResult> Take(int take);

    ISpecificationBuilder<T, TResult> AsNoTraking();
    ISpecificationBuilder<T, TResult> AsTracking();
    IOrderSpecificationBuilder<T> OrderBy(Expression<Func<T, object>> orderByExpression);
    IOrderSpecificationBuilder<T> OrderByDescending(Expression<Func<T, object>> orderByExpression);

    ISpecificationBuilder<T, TResult> Select(Expression<Func<T, TResult>> selector);
    ISpecificationBuilder<T, TResult> SelectMany(Expression<Func<T, IEnumerable<TResult>>> selector);
}
public interface IOrderSpecificationBuilder<T> : ISpecificationBuilder<T>
{
    IOrderSpecificationBuilder<T> ThenBy(Expression<Func<T, object>> orderByExpression);
    IOrderSpecificationBuilder<T> ThenByDescending(Expression<Func<T, object>> orderByExpression);
}   



public interface IIncludeSpecificationBuilder<T, TProperty> : ISpecificationBuilder<T> 
{
    IIncludeSpecificationBuilder<T,TNext> ThenInclude<TNext>
        (Expression<Func<TProperty, TNext>> includeExpression);
}

public interface IIncludeCollectionSpecificationBuilder<T, TElement> : ISpecificationBuilder<T> 
{
    IIncludeSpecificationBuilder<T, TNext> ThenInclude<TNext>
        (Expression<Func<TElement, TNext>> includeExpression);
}