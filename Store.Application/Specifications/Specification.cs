using Store.Domain.Specifications;
using System.Linq.Expressions;

namespace Store.Application.Specifications;

public class Specification<T> : ISpecification<T> 
{
    private readonly List<Expression<Func<T, bool>>> _whereExpressions = [];
    private readonly List<Expression<Func<T, object>>> _includes = [];
    private readonly List<IncludeExpressionInfo> _includeExpressions = [];
    private readonly List<OrderExpressioinInfo<T>> _orderExpressions = [];

    protected ISpecificationBuilder<T> Query => new SpecificationBuilder<T>(this);

    public IReadOnlyList<Expression<Func<T, bool>>> WhereExpression => _whereExpressions;

    public IReadOnlyList<Expression<Func<T, object>>> Includes => _includes;

    public IReadOnlyList<IncludeExpressionInfo> IncludeExpressions => _includeExpressions;

    public IReadOnlyList<OrderExpressioinInfo<T>> OrderExpressions => _orderExpressions;



    public void AddWhere(Expression<Func<T, bool>> expression)
    {
        _whereExpressions.Add(expression);
    }
    public void AddOrder(OrderExpressioinInfo<T> expression)
    {
        _orderExpressions.Add(expression);
    }

    public Expression<Func<T,object>> AddInclude<TResult>(Expression<Func<T, TResult>> expression)
    {
        Expression<Func<T, object>> includeExpression = Expression.Lambda<Func<T, object>>(
            expression.Body, 
            expression.Parameters);
        _includes.Add(includeExpression);
        return includeExpression;
    }
    public void AddThenInclude(LambdaExpression expression , LambdaExpression parent)
    {
        _includeExpressions.Add(new IncludeExpressionInfo(expression, parent));
    }
   
    public void SetTracking()
     => IsTrackingEnabled = true;
    public void SetNoTracking()
     => IsTrackingEnabled = false;
    public void SetSkip(int skip)
      => Skip = skip;
    public void SetTake(int take)
     => Take = take;
    public int? Skip { get; private set; }

    public int? Take { get; private set; }

    public bool IsPagingEnabled => Skip.HasValue || Take.HasValue;

    public bool IsTrackingEnabled { get;private set; } 
}
public class Specification<T, TResult> : Specification<T>, ISpecification<T, TResult> where T : class
{
    protected ISpecificationBuilder<T,TResult> Query => new SpecificationBuilder<T,TResult>(this);

    public Expression<Func<T, TResult>>? Selector { get; private set; }
    public Expression<Func<T, IEnumerable<TResult>>>? SelectorMany { get; private set; }
    public void SetSelector(Expression<Func<T, TResult>> selector)
     => Selector = selector;
    public void SetSelectMany(Expression<Func<T, IEnumerable<TResult>>> selectorMany)
     => SelectorMany = selectorMany;
}