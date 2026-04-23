namespace B2B.Application.Common.Models;

public sealed record PagedResult<T>(    
    IReadOnlyList<T> Items,
    int TotalCount, 
    int Page, 
    int PageSize)
{
    public int TotalPages =>
        PageSize > 0
            ? (int)Math.Ceiling(TotalCount / (double)PageSize)
            : 0;

    /// <summary>True when there is at least one more page after the current one.</summary>
    public bool HasNextPage => Page < TotalPages;

    /// <summary>True when the current page is not the first page.</summary>
    public bool HasPreviousPage => Page > 1;
}