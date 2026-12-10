namespace Tourkit.Api.Models.Responses;

/// <summary>Một trang kết quả theo kiểu offset (page/pageSize) kèm tổng số dòng.</summary>
public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
