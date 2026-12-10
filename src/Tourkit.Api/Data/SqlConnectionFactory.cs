using Microsoft.Data.SqlClient;

namespace Tourkit.Api.Data;

/// <summary>Tạo SqlConnection mới (chưa mở) cho Dapper. Connection pooling do SqlClient lo.</summary>
public interface ISqlConnectionFactory
{
    SqlConnection Create();
}

public sealed class SqlConnectionFactory(string connectionString) : ISqlConnectionFactory
{
    public SqlConnection Create() => new(connectionString);
}
