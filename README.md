# Tourkit API Lab

Dự án học: xây dựng REST API .NET 9 trên database có sẵn `DemoStaging222` (CRM quản lý tour),
để **so sánh EF Core và Dapper** trên cùng bài toán và **đo / tối ưu hiệu năng truy vấn**.

- Thiết kế: [docs/superpowers/specs/2026-12-10-tourkit-api-lab-design.md](docs/superpowers/specs/2026-12-10-tourkit-api-lab-design.md)
- Kế hoạch: [docs/superpowers/plans/2026-12-10-tourkit-api-lab.md](docs/superpowers/plans/2026-12-10-tourkit-api-lab.md)

## Yêu cầu môi trường

- .NET SDK 9 (Visual Studio 2022 17.12+ nếu dùng VS)
- SQL Server tại `localhost` (Windows Authentication) có database `DemoStaging222`
- Công cụ EF cài local: `dotnet tool restore` (dotnet-ef 9.0.23)

Connection string nằm trong `src/Tourkit.Api/appsettings.json` (`ConnectionStrings:Tourkit`).

## Chạy

```powershell
dotnet run --project src/Tourkit.Api
```

Mở `https://localhost:7230/swagger` (hoặc `http://localhost:5194/swagger`) để thử API.
Ở môi trường Development, console in ra mọi câu SQL mà EF Core và Dapper chạy.

Mọi endpoint nhận `?impl=` để chọn phương án truy vấn (ví dụ `ef`, `dapper`, `ef-naive`…).
Response có header `X-Impl` (phương án đã dùng) và `X-Elapsed-Ms` (thời gian xử lý).

## Test

```powershell
dotnet test
```

Test chạy trên DB thật. Test của mỗi bài khẳng định **mọi phương án trả cùng dữ liệu** — điều kiện để so sánh công bằng.

## Benchmark

```powershell
dotnet run -c Release --project benchmarks/Tourkit.Benchmarks -- --filter *Customer*
```

## Bài học

| # | Bài | Ghi chú & số đo |
|---|---|---|
| 0 | Baseline: backup, danh sách index ban đầu | [sql/00-baseline/notes.md](sql/00-baseline/notes.md) |
| 1 | Danh sách khách hàng — projection, index | `sql/01-customers-list/notes.md` |
| 2 | Chi tiết khách hàng — N+1, Include/Split, polymorphic tour | `sql/02-customer-detail/notes.md` |
| 3 | Tìm tour / tour FIT — sargability, covering index | `sql/03-tours-search/notes.md` |
| 4 | Log hoạt động — offset vs keyset | `sql/04-activity-logs/notes.md` |
| 5 | Thông báo — cập nhật hàng loạt, trigger | `sql/05-notifications/notes.md` |
| 6 | Báo cáo doanh thu — GroupBy, SQL thô, stored procedure | `sql/06-revenue-report/notes.md` |
| 7 | Tour đang theo dõi — chuỗi ID phân tách dấu phẩy | `sql/07-followed-tours/notes.md` |
| 8 | Tạo booking — transaction, trigger | `sql/08-create-booking/notes.md` |
| 9 | (Tùy chọn) EF nâng cao — compiled query, pooling | `sql/09-ef-advanced/notes.md` |

## Khôi phục DB về trạng thái gốc

Chạy `sql/00-baseline/restore.sql` (SSMS), rồi chạy lần lượt `index-up.sql` của các bài 01 → N nếu muốn tái lập bài N.
