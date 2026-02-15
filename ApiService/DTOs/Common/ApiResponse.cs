namespace ApiServices.DTOs.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }
    public int StatusCode { get; set; }
}

public class PaginatedResponse<T>
{
    public List<T> Data { get; set; } = new();
    public PaginationMetadata Pagination { get; set; } = new();
}

public class PaginationMetadata
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public bool HasPrevious { get; set; }
    public bool HasNext { get; set; }
}

public class ErrorResponse
{
    public string? Message { get; set; }
    public int StatusCode { get; set; }
    public List<ValidationError>? Errors { get; set; }
    public string? TraceId { get; set; }
    public DateTime Timestamp { get; set; }
}

public class ValidationError
{
    public string? Field { get; set; }
    public string? Message { get; set; }
    public string? Code { get; set; }
}