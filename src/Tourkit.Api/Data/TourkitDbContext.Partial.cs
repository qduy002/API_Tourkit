using Microsoft.EntityFrameworkCore;

namespace Tourkit.Api.Data;

/// <summary>
/// Phần mở rộng tự viết của DbContext. TourkitDbContext.cs và Data/Entities/*.cs là file do
/// `dotnet ef dbcontext scaffold` sinh ra — có thể bị ghi đè khi scaffold lại, nên KHÔNG sửa trực tiếp.
/// Mọi cấu hình bổ sung (quan hệ không có FK trong DB, khóa cho bảng thiếu PK…) nằm trong Data/Configurations.
/// </summary>
public partial class TourkitDbContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TourkitDbContext).Assembly);
    }
}
