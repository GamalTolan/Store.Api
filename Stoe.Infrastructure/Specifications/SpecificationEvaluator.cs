using Microsoft.EntityFrameworkCore;
using Store.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Store.Infrastructure.Specifications;

public class SpecificationEvaluator 
{
    public static IQueryable<T> GetQuery<T>(ISpecification<T> specification , IQueryable<T> inbutQuery ,bool applyPaging = false) where T : class
    {
        var query = inbutQuery;
        query= ApplyPredicate(specification, query);
        query = ApplyIncludes(specification, query);
        query = ApplyOrdering(specification, query);
        if (applyPaging)
          query = ApplyPaging(specification, query);

        query = ApplyTracking(specification, query);

        return query;   

    }

    public static IQueryable<TResult> GetQuery<T, TResult>(
    ISpecification<T, TResult> specification,
    IQueryable<T> inputQuery)
    where T : class
    {
        
        var query = GetQuery((ISpecification<T>)specification, inputQuery, true);

        if (specification.Selector is not null)
        {
            return query.Select(specification.Selector);
        }

        if (specification.SelectorMany is not null)
        {
            return query.SelectMany(specification.SelectorMany);
        }

        throw new InvalidOperationException(
            "A selector is required for a projected specification.");
    }
    public static IQueryable<T> GetCountQuery<T>(ISpecification<T> specification, IQueryable<T> inputQuery) where T : class
    {   
        var query = ApplyPredicate(specification, inputQuery);
        return ApplyTracking(specification, query);
    }
    private static IQueryable<T> ApplyIncludes<T>
        (ISpecification<T> specification, IQueryable<T> query) 
        where T : class
    {
        if (specification.Includes.Count == 0)
            return query;

        var pathMap = new Dictionary<LambdaExpression, string>();

        foreach(var include in specification.Includes)
        {
           var path = GetMemberPath(include.Body);
            query = query.Include(path);
            pathMap[include] = path;

        }

        foreach (var includeExpression in specification.IncludeExpressions)
        {
           

            if (!pathMap.TryGetValue(includeExpression.PreviousExpression, out var parentPath))
            {
                throw
                    new InvalidOperationException
                    ("The previous expression must be included before including a child expression.");

            }

            var path = $"{parentPath}.{GetMemberPath(includeExpression.LambdaExpression.Body)}";
            query = query.Include(path);
            pathMap[includeExpression.LambdaExpression] = path;

        }
        return query;
    }
    private static string GetMemberPath(Expression excpression)
    {
        if (excpression is MemberExpression memberExpression)
            return memberExpression.Member.Name;
        throw new NotSupportedException("Only member expressions are supported.");
    }

    public static IQueryable<T> ApplyPredicate<T>(ISpecification<T> specification, IQueryable<T> query)
    {
        foreach (var whereExpression in specification.WhereExpression)
        {
            query = query.Where(whereExpression);
        }
        return query;
    }
    public static IQueryable<T> ApplyOrdering<T>(ISpecification<T> specification, IQueryable<T> query)
    {
      if (specification.OrderExpressions.Count ==0)
            return query;
        IOrderedQueryable<T> orderedQuery = null;
        foreach (var orderExpression in specification.OrderExpressions)
        {
            switch (orderExpression.OrderType)
            {
                case OrderType.OrderBy:
                   orderedQuery = query.OrderBy(orderExpression.Expression);
                    query = orderedQuery;
                    break;
                case OrderType.OrderByDescending:
                    orderedQuery = query.OrderByDescending(orderExpression.Expression);
                    query = orderedQuery;
                    break;
                case OrderType.ThenBy:
                    orderedQuery = orderedQuery.ThenBy(orderExpression.Expression);
                    query = orderedQuery;
                    break;
                case OrderType.ThenByDescending:
                    orderedQuery = orderedQuery.ThenByDescending(orderExpression.Expression);
                    query = orderedQuery;  
                    break;

                default:
                    throw new ArgumentOutOfRangeException();



            }
        }
        return query;
    }
    public static IQueryable<T> ApplyPaging<T>(ISpecification<T> specification, IQueryable<T> query)
    {
        if (specification.IsPagingEnabled)
        {
            if (specification.Skip is int skip)
            {
                query = query.Skip(skip);
            }
            if (specification.Take is int take)
            {
                query = query.Take(take);
            }
        }
        return query;
    }   
    public static IQueryable<T> ApplyTracking<T>
        (ISpecification<T> specification, IQueryable<T> query) where T :class
    {
        if (!specification.IsTrackingEnabled)
        {
            query = query.AsNoTracking();
        }
        return query;
    }
}
