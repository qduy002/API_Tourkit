namespace Tourkit.Api.Common;

/// <summary>
/// Danh sách các "phương án truy vấn" (impl key) đã đăng ký cho một interface repository,
/// ví dụ ICustomerRepository: ef, ef-entity, dapper. Dùng để kiểm tra ?impl= và để test duyệt mọi phương án.
/// Được tạo và điền bởi <see cref="Extensions.ServiceCollectionExtensions.AddKeyedRepository{TRepo, TImpl}"/>.
/// </summary>
public sealed class ImplCatalog<TRepo>
{
    private readonly List<string> _keys = [];

    public IReadOnlyList<string> Keys => _keys;

    /// <summary>Key dùng khi client không truyền ?impl=. Mặc định là key đăng ký đầu tiên.</summary>
    public string DefaultKey { get; private set; } = string.Empty;

    internal void Add(string key, bool isDefault)
    {
        if (_keys.Contains(key, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Impl key '{key}' đã được đăng ký cho {typeof(TRepo).Name}.");
        }

        _keys.Add(key);
        if (isDefault || _keys.Count == 1)
        {
            DefaultKey = key;
        }
    }
}
