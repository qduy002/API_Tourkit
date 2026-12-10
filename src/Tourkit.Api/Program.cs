using Tourkit.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("Tourkit")
    ?? throw new InvalidOperationException("Thiếu ConnectionStrings:Tourkit trong appsettings.json");
builder.Services.AddTourkitData(connectionString, logSql: builder.Environment.IsDevelopment());

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Cho phép project test dùng WebApplicationFactory<Program>.
public partial class Program;
