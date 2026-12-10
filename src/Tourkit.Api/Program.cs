using Tourkit.Api.Extensions;
using Tourkit.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

var connectionString = builder.Configuration.GetConnectionString("Tourkit")
    ?? throw new InvalidOperationException("Thiếu ConnectionStrings:Tourkit trong appsettings.json");

builder.Services.AddTourkitData(connectionString, logSql: builder.Environment.IsDevelopment());
builder.Services.AddTourkitRepositories();

// Lỗi luôn trả theo chuẩn ProblemDetails (application/problem+json).
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();

builder.Services.AddControllers();
builder.Services.AddOpenApi(); // sinh tài liệu /openapi/v1.json

var app = builder.Build();

// ---------- HTTP pipeline ----------

app.UseMiddleware<RequestTimingMiddleware>(); // đầu pipeline: header X-Elapsed-Ms, X-Impl
app.UseExceptionHandler();   // exception → ProblemDetails (ProblemDetailsExceptionHandler)
app.UseStatusCodePages();    // 404/405… không có body → ProblemDetails

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Giao diện thử API tại /swagger, đọc tài liệu do Microsoft.AspNetCore.OpenApi sinh ra.
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Tourkit API"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Cho phép project test dùng WebApplicationFactory<Program>.
public partial class Program;
