namespace Ecommerce.Application.DTOs;

public class PagedResult<T>(List<T> data, int totalCount, int pageSize, int pageNumber)
{
    public List<T> Data { get; private set; } = data;

    public int TotalCount { get; private set; } = totalCount;

    public int PageSize { get; private set; } = pageSize;
    public int PageNumber { get; private set; } = pageNumber;

    public int TotalPages { get; private set; } = (int)Math.Ceiling(totalCount / (double)pageSize);

    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
