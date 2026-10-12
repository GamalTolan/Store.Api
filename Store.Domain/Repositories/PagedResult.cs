namespace Store.Domain.Reposirories;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount)
{
}
