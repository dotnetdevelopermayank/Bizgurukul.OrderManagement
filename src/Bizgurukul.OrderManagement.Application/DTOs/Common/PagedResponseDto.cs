namespace Bizgurukul.OrderManagement.Application.DTOs.Common;

public class PagedResponseDto<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalRecords { get; set; }

    public int TotalPages =>
        PageSize > 0
            ? (int)Math.Ceiling((double)TotalRecords / PageSize)
            : 0;
}