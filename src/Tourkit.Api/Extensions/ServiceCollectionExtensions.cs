using Microsoft.EntityFrameworkCore;
using Tourkit.Api.Data;

namespace Tourkit.Api.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Đăng ký tầng dữ liệu: TourkitDbContext (EF Core) và ISqlConnectionFactory (Dapper), cùng một connection string.
    /// </summary>
    /// <param name="logSql">true: in mọi câu SQL EF sinh ra (kèm giá trị tham số) ra console — bật ở Development, tắt khi benchmark.</param>
    public static IServiceCollection AddTourkitData(this IServiceCollection services, string connectionString, bool logSql)
    {
        services.AddDbContext<TourkitDbContext>(options =>
        {
            // DemoStaging222 chạy ở compatibility level 110 (SQL Server 2012) dù server là 2022.
            // Mặc định EF 9 giả định level 160 và dịch list.Contains(x) thành OPENJSON — hàm chỉ có từ level 130
            // → lỗi "Incorrect syntax near '$'". Khai báo đúng level để EF sinh IN (...) thay thế.
            options.UseSqlServer(connectionString, sql => sql.UseCompatibilityLevel(110));

            // Mặc định không tracking: phần lớn API chỉ đọc. Chỗ cần ghi sẽ dùng Add/Attach hoặc AsTracking() tường minh.
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

            if (logSql)
            {
                options.LogTo(Console.WriteLine, [DbLoggerCategory.Database.Command.Name], LogLevel.Information);
                options.EnableSensitiveDataLogging();
            }
        });

        services.AddSingleton<ISqlConnectionFactory>(new SqlConnectionFactory(connectionString));

        return services;
    }
}
