using System.Diagnostics;
using System.Globalization;
using Tourkit.Api.Common;

namespace Tourkit.Api.Middlewares;

/// <summary>
/// Đo thời gian xử lý mỗi request và trả về qua header:
///   - X-Elapsed-Ms: số mili-giây từ lúc vào pipeline tới lúc bắt đầu gửi response.
///   - X-Impl: phương án truy vấn thực sự được dùng (do RepositoryResolver ghi vào HttpContext.Items).
/// Đặt ĐẦU pipeline để đo trọn cả các middleware phía sau.
/// </summary>
public sealed class RequestTimingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        context.Response.OnStarting(() =>
        {
            var elapsedMs = stopwatch.Elapsed.TotalMilliseconds;
            context.Response.Headers["X-Elapsed-Ms"] = elapsedMs.ToString("0.###", CultureInfo.InvariantCulture);

            if (context.Items.TryGetValue(RepositoryResolver<object>.HttpContextItemKey, out var impl) && impl is string key)
            {
                context.Response.Headers["X-Impl"] = key;
            }

            return Task.CompletedTask;
        });

        await next(context);
    }
}
