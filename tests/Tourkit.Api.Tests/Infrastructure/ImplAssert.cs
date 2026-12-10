using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Tourkit.Api.Common;

namespace Tourkit.Api.Tests.Infrastructure;

/// <summary>
/// Công cụ so khớp "mọi phương án truy vấn trả cùng dữ liệu" — nền tảng để phép so sánh EF vs Dapper công bằng.
/// </summary>
public static class ImplAssert
{
    /// <summary>
    /// Gọi <paramref name="call"/> với MỌI key đã đăng ký trong <see cref="ImplCatalog{TRepo}"/> (mỗi key một DI scope riêng),
    /// rồi khẳng định kết quả của từng key tương đương kết quả của <paramref name="referenceKey"/>.
    /// </summary>
    /// <param name="exclude">Các key bỏ qua (ví dụ phương án trả dạng dữ liệu khác).</param>
    public static async Task AllEqualAsync<TRepo, TResult>(
        IServiceProvider root,
        Func<TRepo, Task<TResult>> call,
        string referenceKey,
        params string[] exclude)
        where TRepo : notnull
    {
        var catalog = root.GetRequiredService<ImplCatalog<TRepo>>();
        catalog.Keys.ShouldContain(referenceKey);

        var expected = await RunAsync(root, call, referenceKey);

        foreach (var key in catalog.Keys.Where(k => k != referenceKey && !exclude.Contains(k)))
        {
            var actual = await RunAsync(root, call, key);
            actual.ShouldBeEquivalentTo(expected, $"impl '{key}' trả kết quả khác impl tham chiếu '{referenceKey}'");
        }
    }

    public static async Task<TResult> RunAsync<TRepo, TResult>(IServiceProvider root, Func<TRepo, Task<TResult>> call, string key)
        where TRepo : notnull
    {
        using var scope = root.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredKeyedService<TRepo>(key);
        return await call(repo);
    }
}
