using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Tourkit.Api.Common;
using Tourkit.Api.Extensions;
using Tourkit.Api.Middlewares;
using Tourkit.Api.Tests.Infrastructure;

namespace Tourkit.Api.Tests;

[Collection("db")]
public class InfrastructureTests(TourkitApiFactory factory)
{
    [Fact]
    public async Task OpenApiDocument_IsServed()
    {
        var response = await factory.CreateClient().GetAsync("/openapi/v1.json");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SwaggerUi_IsServed()
    {
        var response = await factory.CreateClient().GetAsync("/swagger/index.html");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Responses_HaveElapsedHeader()
    {
        var response = await factory.CreateClient().GetAsync("/openapi/v1.json");

        response.Headers.TryGetValues("X-Elapsed-Ms", out var values).ShouldBeTrue();
        double.TryParse(values!.Single(), System.Globalization.CultureInfo.InvariantCulture, out _).ShouldBeTrue();
    }

    [Fact]
    public async Task UnknownRoute_Returns404()
    {
        var response = await factory.CreateClient().GetAsync("/api/khong-ton-tai");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public void Resolver_UnknownKey_Throws()
    {
        var services = new ServiceCollection();
        services.AddKeyedRepository<IFakeRepo, FakeEfRepo>("ef", isDefault: true);
        services.AddKeyedRepository<IFakeRepo, FakeDapperRepo>("dapper");
        services.AddTourkitRepositories();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var resolver = scope.ServiceProvider.GetRequiredService<RepositoryResolver<IFakeRepo>>();

        var ex = Should.Throw<InvalidImplException>(() => resolver.Resolve("abc"));
        ex.Impl.ShouldBe("abc");
        ex.Allowed.ShouldBe(["ef", "dapper"]);

        resolver.Resolve(null).ShouldBeOfType<FakeEfRepo>();
        resolver.Resolve("").ShouldBeOfType<FakeEfRepo>();
        resolver.Resolve("dapper").ShouldBeOfType<FakeDapperRepo>();
    }

    [Fact]
    public async Task InvalidImplException_MapsTo400ProblemDetails()
    {
        var handler = ActivatorUtilities.CreateInstance<ProblemDetailsExceptionHandler>(factory.Services);
        var context = new DefaultHttpContext { RequestServices = factory.Services };
        context.Response.Body = new MemoryStream();

        var handled = await ((IExceptionHandler)handler).TryHandleAsync(
            context, new InvalidImplException("abc", ["ef", "dapper"]), CancellationToken.None);

        handled.ShouldBeTrue();
        context.Response.StatusCode.ShouldBe(StatusCodes.Status400BadRequest);
        context.Response.ContentType.ShouldNotBeNull().ShouldStartWith("application/problem+json");

        context.Response.Body.Position = 0;
        using var json = await JsonDocument.ParseAsync(context.Response.Body);
        json.RootElement.GetProperty("title").GetString().ShouldBe("Invalid impl");
        json.RootElement.GetProperty("allowedImpls").EnumerateArray().Select(e => e.GetString()).ShouldBe(["ef", "dapper"]);
    }

    public interface IFakeRepo;
    public sealed class FakeEfRepo : IFakeRepo;
    public sealed class FakeDapperRepo : IFakeRepo;
}
