namespace Tourkit.Api.Tests.Infrastructure;

/// <summary>
/// Mọi test chạm DB thật nằm trong collection "db": dùng chung một <see cref="TourkitApiFactory"/>
/// và chạy tuần tự (xUnit không chạy song song các test cùng collection), tránh các test ghi dữ liệu giẫm lên nhau.
/// </summary>
[CollectionDefinition("db")]
public class DbCollection : ICollectionFixture<TourkitApiFactory>;
