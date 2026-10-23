using FluentValidation;
using Store.Application.Products.Qureies;

namespace Store.Application.Products.Validator;

public class GetPagedProductsQueryValidator : AbstractValidator<GetPagedProductsQuery>
{
    public GetPagedProductsQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithErrorCode("Products.PageNumber.Invalid")
            .WithMessage("Page number must be greater than or equal to 1.");

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 500)
            .WithErrorCode("Products.PageSize.Invalid")
            .WithMessage("Page size must be between 1 and 500.");
        RuleFor(query => query.Search)
            .MaximumLength(100)
            .WithErrorCode("Products.Search.Invalid")
            .WithMessage("Search term must not exceed 100 characters.");
    }
}
