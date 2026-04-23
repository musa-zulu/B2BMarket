using FluentValidation;

namespace B2B.Application.Products.Commands.Queries.BrowseProducts;

public sealed class BrowseProductsQueryValidator : AbstractValidator<BrowseProductsQuery>
{
    private static readonly HashSet<string> AllowedSortFields =
        new(StringComparer.OrdinalIgnoreCase) { "name", "price", "quantity" };

    public BrowseProductsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.SortBy)
            .Must(s => AllowedSortFields.Contains(s))
            .WithMessage("sortBy must be one of: name, price, quantity.");
    }
}