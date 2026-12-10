namespace Tourkit.Api.Models.Responses;

/// <summary>
/// Một trang kết quả theo kiểu keyset/cursor: client gửi lại <see cref="NextCursor"/> (qua ?afterId=) để lấy trang kế.
/// <see cref="NextCursor"/> = null khi đã hết dữ liệu. Không có tổng số dòng — đó chính là cái giá để nhanh.
/// </summary>
public sealed record CursorResponse<T>(IReadOnlyList<T> Items, long? NextCursor);
