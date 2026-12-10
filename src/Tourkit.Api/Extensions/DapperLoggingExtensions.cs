using System.Text.Json;

namespace Tourkit.Api.Extensions;

public static class DapperLoggingExtensions
{
    /// <summary>
    /// Ghi câu SQL và tham số mà repository Dapper sắp chạy — để người học so sánh ngang hàng
    /// với câu SQL mà EF Core log ra (cùng hiện trên console khi chạy Development).
    /// Logger nên được tạo với category "Dapper" (ILoggerFactory.CreateLogger("Dapper")).
    /// </summary>
    public static void LogDapperSql(this ILogger logger, string sql, object? param)
    {
        if (!logger.IsEnabled(LogLevel.Information))
        {
            return;
        }

        var parameters = param is null ? "(none)" : JsonSerializer.Serialize(param);
        logger.LogInformation("Executing Dapper SQL\nParameters: {Parameters}\n{Sql}", parameters, sql.Trim());
    }
}
