using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Tourkit.Api.Common;
using Tourkit.Api.Data;
using Tourkit.Api.Tests.Infrastructure;

namespace Tourkit.Api.Tests;

/// <summary>
/// Kiểm tra tầng dữ liệu: DbContext và kết nối Dapper trỏ đúng DemoStaging222,
/// và mẫu nối "polymorphic" (tour_id trỏ tours hoặc tour_samples tùy booking_type) cho kết quả đúng.
/// Số liệu tính tại baseline (sql/00-baseline).
/// </summary>
[Collection("db")]
public class DataSmokeTests(TourkitApiFactory factory)
{
    [Fact]
    public async Task DbContext_CountsMatchDatabase()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TourkitDbContext>();

        (await db.Customers.CountAsync()).ShouldBe(36180);
        (await db.ActivityLogsNewVersions.CountAsync()).ShouldBe(108998);
        (await db.TourSamples.CountAsync()).ShouldBe(1959);
    }

    [Fact]
    public async Task Dapper_CountsMatchDatabase()
    {
        var connections = factory.Services.GetRequiredService<ISqlConnectionFactory>();
        await using var connection = connections.Create();

        var count = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM customers");

        count.ShouldBe(36180);
    }

    [Fact]
    public async Task Customer26_TourLookupByKind()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TourkitDbContext>();

        // Mẫu nối polymorphic: mỗi bảng tour là một LEFT JOIN có thêm điều kiện loại.
        var rows = await (
            from tc in db.TourCustomers
            where tc.CustomerId == 26
            from g in db.Tours.Where(t => t.Id == tc.TourId && tc.BookingType != TourKinds.FitBookingType).DefaultIfEmpty()
            from s in db.TourSamples.Where(t => t.Id == tc.TourId && tc.BookingType == TourKinds.FitBookingType).DefaultIfEmpty()
            select new
            {
                tc.Id,
                tc.TourId,
                tc.BookingType,
                TourCode = s != null ? s.TourCode : g != null ? g.TourCode : null,
                Found = s != null || g != null,
            }).ToListAsync();

        rows.Count.ShouldBe(1354);
        rows.Count(r => r.BookingType == TourKinds.FitBookingType).ShouldBe(103);
        rows.Count(r => !r.Found).ShouldBe(143);

        // Booking FIT có tour_id trùng id của một tour đoàn: phải lấy mã từ tour_samples, không phải tours.
        var fitTourIds = rows.Where(r => r.BookingType == TourKinds.FitBookingType && r.TourId != null)
                             .Select(r => r.TourId!.Value).Distinct().ToList();
        var groupCodes = await db.Tours.Where(t => fitTourIds.Contains(t.Id)).ToDictionaryAsync(t => t.Id, t => t.TourCode);
        var sampleCodes = await db.TourSamples.Where(t => fitTourIds.Contains(t.Id)).ToDictionaryAsync(t => t.Id, t => t.TourCode);

        var colliding = rows.Where(r => r.BookingType == TourKinds.FitBookingType && r.TourId != null && groupCodes.ContainsKey(r.TourId.Value)).ToList();
        colliding.Count.ShouldBe(14);
        colliding.ShouldAllBe(r => r.TourCode == sampleCodes[r.TourId!.Value]);
        colliding.ShouldContain(r => r.TourCode != groupCodes[r.TourId!.Value]);
    }
}
