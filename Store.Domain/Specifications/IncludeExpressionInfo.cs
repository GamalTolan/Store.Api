using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Store.Domain.Specifications;

public record IncludeExpressionInfo(LambdaExpression LambdaExpression, LambdaExpression PreviousExpression)
{
}
