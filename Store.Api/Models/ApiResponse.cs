using System.Text.Json.Serialization;

namespace Store.Api.Models;

public class ApiResponse
{
    public bool Success { get; set; } = true;
    public string? Message { get; set; }
    public ApiMeta Meta { get; set; } = new();

    public static ApiResponse Ok(string traceId, string? message = null)
    {
        return new ApiResponse
        {
            Success = true,
            Message = message,
            Meta = new ApiMeta { TraceId = traceId }
        };
    }
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; set; }

    public static ApiResponse<T> Ok(
        T? data,
        string traceId,
        string? message = null,
        PaginationMeta? paginationMeta = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message,
            Meta = new ApiMeta
            {
                TraceId = traceId,
                PaginationMeta = paginationMeta
            }
        };
    }
}
public class ApiMeta()
{
    public string TraceId { get; set; } = string.Empty;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PaginationMeta? PaginationMeta { get; set; }
}
public class PaginationMeta
{
    public int Page { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public int TotalPages { get; }
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;

    public PaginationMeta(int page, int pageSize, int totalCount)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page), "Page must be at least 1.");
        if (pageSize < 1)
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be at least 1.");
        if (totalCount < 0)
            throw new ArgumentOutOfRangeException(nameof(totalCount), "Total count cannot be negative.");

        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
        TotalPages = totalCount == 0  
            ? 0
            : (int)Math.Ceiling(totalCount / (double)pageSize);
    }

    public static PaginationMeta Create(int page, int pageSize, int totalCount)
        => new PaginationMeta(page, pageSize, totalCount);
}
