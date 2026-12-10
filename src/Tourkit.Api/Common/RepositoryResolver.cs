namespace Tourkit.Api.Common;

/// <summary>
/// Chọn cài đặt repository theo giá trị ?impl= của request (EF, Dapper hay một biến thể).
/// Service gọi <see cref="Resolve"/>; key thực sự được dùng ghi vào HttpContext.Items["impl"]
/// để RequestTimingMiddleware trả về header X-Impl.
/// </summary>
public sealed class RepositoryResolver<TRepo>(
    IServiceProvider serviceProvider,
    ImplCatalog<TRepo> catalog,
    IHttpContextAccessor? httpContextAccessor = null)
    where TRepo : notnull
{
    public const string HttpContextItemKey = "impl";

    public TRepo Resolve(string? impl)
    {
        var key = string.IsNullOrWhiteSpace(impl) ? catalog.DefaultKey : impl.Trim();

        var match = catalog.Keys.FirstOrDefault(k => string.Equals(k, key, StringComparison.OrdinalIgnoreCase))
                    ?? throw new InvalidImplException(key, catalog.Keys);

        if (httpContextAccessor?.HttpContext is { } httpContext)
        {
            httpContext.Items[HttpContextItemKey] = match;
        }

        return serviceProvider.GetRequiredKeyedService<TRepo>(match);
    }
}
