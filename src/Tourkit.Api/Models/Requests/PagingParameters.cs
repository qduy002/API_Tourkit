using System.ComponentModel.DataAnnotations;

namespace Tourkit.Api.Models.Requests;

/// <summary>
/// Tham số chung của các endpoint danh sách (đọc từ query string, ví dụ ?page=2&amp;pageSize=50&amp;impl=dapper).
/// Sai giới hạn → [ApiController] tự trả 400 ValidationProblemDetails.
/// </summary>
public class PagingParameters
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    /// <summary>Phương án truy vấn (ef, dapper, …). Bỏ trống = phương án mặc định của endpoint.</summary>
    public string? Impl { get; set; }
}
