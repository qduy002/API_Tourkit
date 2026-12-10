using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tourkit.Api.Tests.Infrastructure;

/// <summary>
/// Dựng toàn bộ ứng dụng Tourkit.Api trong bộ nhớ (TestServer) với môi trường Development,
/// dùng chung cấu hình thật (appsettings + DemoStaging222). Các test lấy service qua <see cref="WebApplicationFactory{TEntryPoint}.Services"/>
/// hoặc gọi HTTP qua <see cref="WebApplicationFactory{TEntryPoint}.CreateClient()"/>.
/// </summary>
public class TourkitApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
    }
}
