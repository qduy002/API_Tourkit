# Tourkit API Lab — Kế hoạch triển khai

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Xây dựng một REST API .NET 9 trên DB `DemoStaging222`. Mỗi bài học có nhiều phương án truy vấn: EF Core, Dapper và các biến thể "sai/đúng". Kèm theo là test chứng minh mọi phương án trả cùng dữ liệu, benchmark để đo, và script SQL để tối ưu.

**Architecture:** Một project `Tourkit.Api` tổ chức theo tầng Controllers → Services → Repositories.
- Mỗi phương án truy vấn là một class repository, đăng ký thành keyed service theo key `impl`.
- Service resolve repository theo `?impl=`.
- Project test chạy trên DB thật. Project benchmark gọi thẳng repository.

**Tech Stack:**
- .NET 9, ASP.NET Core Controllers, EF Core 9 (SqlServer), Dapper, Microsoft.Data.SqlClient
- Microsoft.AspNetCore.OpenApi + Swashbuckle.AspNetCore.SwaggerUI
- xUnit, Shouldly, Microsoft.AspNetCore.Mvc.Testing
- BenchmarkDotNet

**Spec:** `docs/superpowers/specs/2026-12-10-tourkit-api-lab-design.md`

## Global Constraints

- Target framework `net9.0` cho mọi project. Gói EF Core dùng `9.*`. Công cụ `dotnet-ef` cài **local** bản `9.*` qua tool manifest. Bản global hiện có là 8.0.10, không dùng.
- Connection string (key `ConnectionStrings:Tourkit`): `Server=localhost;Database=DemoStaging222;Trusted_Connection=True;TrustServerCertificate=True`
- DB-first: **không bao giờ** tạo hay chạy EF migration.
- DemoStaging222 là bản sao dùng một lần, được sửa trực tiếp. Mọi thay đổi index phải có cặp `index-up.sql`/`index-down.sql`.
- Mọi endpoint trả DTO, không trả entity. Cấm xuất hiện các trường `Password`, `PasswordApp`, `PasswordAppCcall` trong bất kỳ DTO nào.
- REST:
  - Route là danh từ số nhiều, kebab-case.
  - Mã trạng thái: 200/201 (`CreatedAtAction` + `Location`)/204/400/404/500.
  - Lỗi luôn là `application/problem+json` (ProblemDetails).
  - Response thành công không bọc envelope. JSON dùng camelCase.
- Phân trang: `page` ≥ 1 (mặc định 1), `pageSize` trong khoảng 1–100 (mặc định 20). Sai giới hạn trả 400 `ValidationProblemDetails`.
- Tham số `?impl=` là tùy chọn. Bỏ trống thì dùng key mặc định của bài. Key không hợp lệ trả 400 ProblemDetails, với `extensions.allowedImpls` liệt kê các key hợp lệ.
- Mọi truy vấn danh sách có thứ tự xác định, ghi rõ trong từng task, để các phương án so khớp được với nhau.
- Mỗi bài có `sql/NN-<slug>/` gồm `query.sql`, `measure.sql` (bật `SET STATISTICS IO, TIME ON`), `index-up.sql`, `index-down.sql`, `notes.md`. `notes.md` ghi: các index đang có lúc đo, `logical reads` và CPU trước/sau, bảng kết quả BenchmarkDotNet.
- Test ghi dữ liệu phải **tự dọn dẹp** bằng cách xóa hoặc khôi phục đúng các dòng mình tạo hay sửa. Thay cho "rollback" trong spec 5.5, vì repository dùng transaction tường minh, xung đột với `TransactionScope` bao ngoài. Dòng audit/notification do trigger sinh ra được phép để lại, vì DB dùng một lần.
- Code comment và `notes.md` viết bằng tiếng Việt. Tên định danh trong code viết tiếng Anh.

## Review Focus

1. **Chuỗi ID phân tách bằng dấu phẩy khớp nhầm.** User `1` không được khớp với tour có `IdsNguoiTheoDoi = '10'` hay `'11,80'`. Test ở Task 11.
2. **Booking phải lấy tour từ đúng bảng, và booking mồ côi vẫn phải xuất hiện.** Booking FIT (`booking_type = 2`) lấy tên tour từ `tour_samples`, kể cả khi id của nó trùng với một tour trong `tours`. Booking mồ côi xuất hiện với `tourTitle = null` ở mọi phương án. Test ở Task 6. Customer 26 có 1.354 booking: 103 FIT, 143 mồ côi thật, 14 booking FIT có id trùng một tour đoàn.
3. **Trang vượt quá cuối danh sách** trả 200 với `items` rỗng và `totalCount` đúng, không phải 404. Test ở Task 5.
4. **Truyền cả `page` lẫn `afterId`** cho activity-logs trả 400 thay vì âm thầm chọn một. Test ở Task 8.
5. **`departureFrom > departureTo`** trả 400 thay vì trả danh sách rỗng. Test ở Task 7.

---

## Bản đồ file

```
Tourkit.sln
.config/dotnet-tools.json
.gitignore
README.md
src/Tourkit.Api/
  Program.cs
  appsettings.json, appsettings.Development.json
  Common/ImplCatalog.cs, InvalidImplException.cs, RepositoryResolver.cs
  Extensions/ServiceCollectionExtensions.cs, DapperLoggingExtensions.cs
  Middlewares/RequestTimingMiddleware.cs, ProblemDetailsExceptionHandler.cs
  Data/TourkitDbContext.cs (scaffold), TourkitDbContext.Partial.cs, SqlConnectionFactory.cs
  Data/Entities/*.cs (scaffold) + Data/Entities/Partials/*.cs (navigation tự thêm)
  Data/Configurations/*Configuration.cs
  Models/Requests/*.cs, Models/Responses/*.cs
  Controllers/*.cs
  Services/Interfaces/*.cs, Services/*.cs
  Repositories/Interfaces/*.cs, Repositories/EfCore/*.cs, Repositories/Dapper/*.cs
tests/Tourkit.Api.Tests/
  Infrastructure/TourkitApiFactory.cs, DbCollection.cs, ImplAssert.cs
  <Lesson>Tests.cs
benchmarks/Tourkit.Benchmarks/
  Program.cs, BenchmarkHost.cs, <Lesson>Benchmarks.cs
sql/00-baseline/ … sql/09-ef-advanced/
```

---

### Task 1: Khung solution, backup DB, thống kê index ban đầu

**Files:**
- Create: `Tourkit.sln`, `.gitignore` (`dotnet new gitignore`), `.config/dotnet-tools.json`
- Create: `src/Tourkit.Api/` (`dotnet new webapi --use-controllers -n Tourkit.Api -f net9.0`). Xóa `WeatherForecast*`.
- Create: `tests/Tourkit.Api.Tests/` (`dotnet new xunit`), `benchmarks/Tourkit.Benchmarks/` (`dotnet new console`), cả hai tham chiếu `Tourkit.Api`.
- Create: `sql/00-baseline/backup.sql`, `restore.sql`, `index-inventory.sql`, `notes.md`

**Interfaces:**
- Produces: cấu trúc solution build được, file `D:\Backup\DemoStaging222_baseline.bak`.

- [ ] **Step 1:** Tạo solution, 3 project, tham chiếu, và tool manifest:
  `dotnet new tool-manifest; dotnet tool install dotnet-ef --version 9.*`.
  Thêm gói vào `Tourkit.Api`:
  - `Microsoft.EntityFrameworkCore.SqlServer` 9.*
  - `Microsoft.EntityFrameworkCore.Design` 9.*
  - `Dapper`
  - `Microsoft.Data.SqlClient`
  - `Swashbuckle.AspNetCore.SwaggerUI`

  Thêm vào project test: `Shouldly`, `Microsoft.AspNetCore.Mvc.Testing` 9.*. Thêm vào project benchmark: `BenchmarkDotNet`.
- [ ] **Step 2:** Viết `backup.sql`:
  `BACKUP DATABASE DemoStaging222 TO DISK = N'D:\Backup\DemoStaging222_baseline.bak' WITH INIT, COPY_ONLY, COMPRESSION`.
  Chỉ ghi `COMPRESSION` nếu bản SQL hỗ trợ (Developer có hỗ trợ).
- [ ] **Step 3:** Viết `restore.sql`: chuyển DB về `SINGLE_USER WITH ROLLBACK IMMEDIATE`, `RESTORE ... WITH REPLACE`, rồi chuyển lại `MULTI_USER`.
- [ ] **Step 4:** Viết `index-inventory.sql`: liệt kê mọi index của các bảng lõi, gồm cột khóa, cột include, và `sys.dm_db_index_usage_stats`.
- [ ] **Step 5:** Tạo thư mục `D:\Backup` nếu chưa có. Chạy `sqlcmd -S localhost -E -C -i sql/00-baseline/backup.sql`.
  Kỳ vọng: `BACKUP DATABASE successfully processed`.
- [ ] **Step 6:** Chạy `index-inventory.sql` và dán kết quả vào `sql/00-baseline/notes.md`.
- [ ] **Step 7:** Chạy `dotnet build`. Kỳ vọng: `Build succeeded`, 0 error.
- [ ] **Step 8:** Commit: `chore: scaffold solution and baseline backup scripts`.

---

### Task 2: Scaffold EF Core, cấu hình quan hệ/trigger, kết nối Dapper

**Files:**
- Create (scaffold): `src/Tourkit.Api/Data/TourkitDbContext.cs`, `Data/Entities/*.cs`
- Create: `Data/TourkitDbContext.Partial.cs`, `Data/Entities/Partials/*.cs`, `Data/Configurations/*Configuration.cs`, `Data/SqlConnectionFactory.cs`, `Common/TourKinds.cs`
- Create: `Extensions/ServiceCollectionExtensions.cs` (phần `AddTourkitData`), `Extensions/DapperLoggingExtensions.cs`
- Create: `tests/Tourkit.Api.Tests/Infrastructure/TourkitApiFactory.cs`, `DbCollection.cs`, `tests/Tourkit.Api.Tests/DataSmokeTests.cs`

**Interfaces:**
- Produces:
  - `TourkitDbContext` với các DbSet, tên lấy theo scaffold, không dùng `--use-database-names`:
    `Tours`, `TourSamples`, `TourCustomers`, `TourSellers`, `Customers`, `CustomerTypes`, `CustomerSources`, `Orders`, `OrderChis`, `Providers`, `Users`, `ActivityLogsNewVersions`, `NotificationOfEachUsers`, `NReceiptVouchers`, `NPaymentVouchers`.
    Tên thực tế lấy theo kết quả scaffold, và các task sau dùng đúng tên đó.
  - Navigation tự thêm:
    - `TourCustomer.Customer`
    - **Không** có navigation từ `TourCustomer`/`Order` sang `Tour` hay `TourSample`, vì `tour_id` trỏ tới một trong hai bảng tùy cột loại (spec §3). Chỗ nào cần tour thì viết phép nối có điều kiện loại.
    - Hằng số `public static class TourKinds { public const byte FitBookingType = 2; }` đặt trong `Common/TourKinds.cs`. Luật: loại 2 → `tour_samples`, loại khác → `tours`.
    - `Customer.TourCustomers`, `Customer.Orders`
    - `Order.Customer`, `Order.Tour`
    - `TourSample.TourSellers` (`tour_sellers` chỉ gắn với tour FIT), `TourSeller.User`
  - `public interface ISqlConnectionFactory { SqlConnection Create(); }`, cài đặt là `SqlConnectionFactory(string connectionString)`.
  - `public static IServiceCollection AddTourkitData(this IServiceCollection s, string connectionString, bool logSql)`
  - `public static void LogDapperSql(this ILogger logger, string sql, object? param)`, log ở mức Information với category `Dapper`.
  - `public class TourkitApiFactory : WebApplicationFactory<Program>` (môi trường `Development`)
  - `[CollectionDefinition("db")] public class DbCollection : ICollectionFixture<TourkitApiFactory>`
  - Các test class sau đều gắn `[Collection("db")]` và nhận `TourkitApiFactory` qua constructor.

- [ ] **Step 1:** Chạy scaffold:
  ```
  dotnet ef dbcontext scaffold "<conn>" Microsoft.EntityFrameworkCore.SqlServer -p src/Tourkit.Api --context TourkitDbContext --context-dir Data --output-dir Data/Entities --namespace Tourkit.Api.Data.Entities --context-namespace Tourkit.Api.Data --no-onconfiguring -t tours -t tour_samples -t tour_customers -t tour_sellers -t customers -t customer_type -t customer_source -t Orders -t Order_Chi -t providers -t users -t ActivityLogsNewVersion -t NotificationOfEachUser -t N_ReceiptVoucher -t N_PaymentVoucher
  ```
  Kỳ vọng: có các file entity và `TourkitDbContext` chứa `partial void OnModelCreatingPartial`.
- [ ] **Step 2: Viết test smoke (sẽ fail vì chưa đăng ký DI).**
  File `DataSmokeTests.cs`:
  - `DbContext_CountsMatchDatabase`: `Customers.CountAsync()` bằng **36180**, `ActivityLogsNewVersions.CountAsync()` bằng **108998**, `TourSamples.CountAsync()` bằng **1959**.
  - `Dapper_CountsMatchDatabase`: `SELECT COUNT(*) FROM customers` bằng **36180**.
  - `Customer26_TourLookupByKind`: dùng LINQ nối có điều kiện loại (loại 2 → `TourSamples`, loại khác → `Tours`), mỗi nhánh là một left join. Với customer 26:
    - tổng **1354** booking;
    - **103** booking loại 2;
    - **143** booking không khớp tour nào (mồ côi thật);
    - **14** booking loại 2 có `tour_id` cũng tồn tại trong `tours`, và vẫn phải lấy tên từ `TourSamples`.

    Test này là mẫu cho phép nối "polymorphic" mà các bài sau dùng lại.

  Lưu ý: số liệu tính tại thời điểm baseline. Nếu task ghi dữ liệu chạy trước thì phải tự dọn dẹp.
- [ ] **Step 3:** Chạy `dotnet test --filter DataSmokeTests`. Kỳ vọng: FAIL (chưa đăng ký `TourkitDbContext`).
- [ ] **Step 4:** Cài đặt các phần sau:
  - `TourkitDbContext.Partial.cs`: `OnModelCreatingPartial` gọi `ApplyConfigurationsFromAssembly`.
  - Mỗi `*Configuration.cs`:
    - Khai báo quan hệ không có FK trong DB bằng `HasOne/WithMany/HasForeignKey`. Các FK `tour_customers.tour_id/customer_id`, `Orders.Tour_Id/Customer_Id` là nullable nên quan hệ optional.
    - Khai báo `ToTable(t => t.HasTrigger("<tên trigger thật>"))` cho mọi bảng lõi có trigger. Lấy tên từ `SELECT name, OBJECT_NAME(parent_id) FROM sys.triggers`.
  - `AddTourkitData`:
    - `AddDbContext`, đặt mặc định `UseQueryTrackingBehavior(NoTracking)`.
    - Khi `logSql` bật: `LogTo(Console.WriteLine, LogLevel.Information)` và `EnableSensitiveDataLogging()`.
    - Đăng ký `ISqlConnectionFactory` dạng singleton.
  - `Program.cs` gọi `AddTourkitData(conn, logSql: env.IsDevelopment())`. Thêm `public partial class Program;` ở cuối file để test dùng được.
- [ ] **Step 5:** Chạy `dotnet test --filter DataSmokeTests`. Kỳ vọng: PASS 3/3.
- [ ] **Step 6:** Commit: `feat: scaffold EF Core model with manual relationships and trigger config`.

---

### Task 3: Hạ tầng API — chọn impl, ProblemDetails, đo thời gian, Swagger UI

**Files:**
- Create: `Common/ImplCatalog.cs`, `Common/InvalidImplException.cs`, `Common/RepositoryResolver.cs`
- Create: `Models/Responses/PagedResponse.cs`, `Models/Responses/CursorResponse.cs`, `Models/Requests/PagingParameters.cs`
- Create: `Middlewares/RequestTimingMiddleware.cs`, `Middlewares/ProblemDetailsExceptionHandler.cs`
- Modify: `Extensions/ServiceCollectionExtensions.cs`, `Program.cs`
- Create: `README.md`
- Test: `tests/Tourkit.Api.Tests/InfrastructureTests.cs`, `tests/Tourkit.Api.Tests/Infrastructure/ImplAssert.cs`

**Interfaces:**
- Produces:
  - `public sealed class ImplCatalog<TRepo> { IReadOnlyList<string> Keys; string DefaultKey; }`. Đăng ký singleton theo từng `TRepo`.
  - `public static IServiceCollection AddKeyedRepository<TRepo, TImpl>(this IServiceCollection s, string key, bool isDefault = false)`. Hàm này đăng ký `AddKeyedScoped<TRepo,TImpl>(key)` và ghi key vào `ImplCatalog<TRepo>`.
  - `public sealed class RepositoryResolver<TRepo>(IServiceProvider sp, ImplCatalog<TRepo> catalog)` với `TRepo Resolve(string? impl)`.
    - `impl` null hoặc rỗng: trả về key mặc định.
    - Key lạ: ném `InvalidImplException(string impl, IReadOnlyList<string> allowed)`.
  - `public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)` với `public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);`
  - `public sealed record CursorResponse<T>(IReadOnlyList<T> Items, long? NextCursor)`
  - `public class PagingParameters { [Range(1,int.MaxValue)] int Page = 1; [Range(1,100)] int PageSize = 20; string? Impl; }`. Các request model danh sách kế thừa class này.
  - Header response: `X-Elapsed-Ms`, và `X-Impl` (service ghi vào `HttpContext.Items["impl"]`, middleware copy ra header).
  - `ImplAssert.AllEqualAsync<TRepo,TResult>(IServiceProvider root, Func<TRepo,Task<TResult>> call, string referenceKey)`: chạy `call` với mọi key trong `ImplCatalog<TRepo>`, mỗi key trong một scope riêng, rồi `ShouldBeEquivalentTo` với kết quả của `referenceKey`.

- [ ] **Step 1: Viết test fail**, file `InfrastructureTests.cs`:
  - `OpenApiDocument_IsServed`: `GET /openapi/v1.json` trả 200.
  - `SwaggerUi_IsServed`: `GET /swagger/index.html` trả 200.
  - `Responses_HaveElapsedHeader`: `GET /openapi/v1.json` có header `X-Elapsed-Ms` parse được thành số.
  - `UnknownRoute_Returns404`: `GET /api/khong-ton-tai` trả 404.
  - `Resolver_UnknownKey_Throws`: dùng `ImplCatalog<IFakeRepo>` với keys `ef`, `dapper`. `Resolve("abc")` ném `InvalidImplException` có `Allowed` là `["ef","dapper"]`. `Resolve(null)` trả impl mặc định.
  - `InvalidImplException_MapsTo400ProblemDetails`: gọi trực tiếp `ProblemDetailsExceptionHandler.TryHandleAsync` với `DefaultHttpContext`. Kỳ vọng status 400, content-type `application/problem+json`, có `allowedImpls`.
- [ ] **Step 2:** Chạy `dotnet test --filter InfrastructureTests`. Kỳ vọng: FAIL.
- [ ] **Step 3:** Cài đặt các phần đã nêu trong Interfaces. Thêm vào `Program.cs`:
  - `AddProblemDetails()`, `AddExceptionHandler<ProblemDetailsExceptionHandler>()`, `UseExceptionHandler()`, `UseStatusCodePages()`
  - `AddOpenApi()` + `MapOpenApi()`
  - `UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json","Tourkit API"))`
  - `UseMiddleware<RequestTimingMiddleware>()`, đặt đầu pipeline

  `ProblemDetailsExceptionHandler` xử lý hai trường hợp:
  - `InvalidImplException`: trả 400, `title = "Invalid impl"`, `extensions["allowedImpls"]`.
  - Mọi exception khác: trả 500, không lộ stack trace ngoài môi trường Development.
- [ ] **Step 4:** Chạy `dotnet test --filter InfrastructureTests`. Kỳ vọng: PASS 6/6.
- [ ] **Step 5:** Viết `README.md` gồm:
  - Yêu cầu môi trường.
  - Cách chạy: `dotnet run --project src/Tourkit.Api` rồi mở `/swagger`.
  - Cách chạy test và benchmark: `dotnet run -c Release --project benchmarks/Tourkit.Benchmarks -- --filter *Customer*`.
  - Danh sách bài học, liên kết tới `sql/NN-*/notes.md`.
- [ ] **Step 6:** Commit: `feat: add impl resolver, ProblemDetails, timing middleware and Swagger UI`.

---

> **Khuôn mẫu chung cho Task 5–12 (mỗi bài một task).** Mỗi task gồm:
> 1. Test so khớp và test REST (viết trước, chạy thấy fail).
> 2. Model request/response.
> 3. Interface repository.
> 4. Các repository theo key.
> 5. Service.
> 6. Controller.
> 7. Đăng ký DI trong `AddTourkitRepositories()` / `AddTourkitServices()`.
> 8. Chạy test thấy pass.
> 9. Thư mục `sql/NN-*`: chạy `measure.sql` trước → `index-up.sql` → chạy `measure.sql` sau → ghi `notes.md`.
> 10. Một class benchmark `[MemoryDiagnoser]`, chạy, dán kết quả vào `notes.md`.
> 11. Commit.
>
> **Benchmark host (làm trong Task 5):** class `BenchmarkHost` có `static IServiceProvider Build()`. Hàm này dựng `ServiceCollection` với `AddTourkitData(conn, logSql:false)`, `AddTourkitRepositories()` và `AddLogging()` không có provider. Mỗi `[Benchmark]` tạo scope, resolve keyed repository theo key, rồi gọi phương thức.
> - Đây là ngoại lệ có chủ đích của khuôn mẫu: benchmark đo truy vấn nên **bỏ qua tầng Service**.

---

> **Đánh số:** không có Task 4. Phần hạ tầng đã gộp vào Task 3, nên Task 5 = bài 1, Task 6 = bài 2, …, Task 13 = bài 9.

---

### Task 5: Bài 1 — Danh sách khách hàng (`GET /api/customers`)

**Files:**
- Create: `Models/Requests/CustomerListParameters.cs`, `Models/Responses/CustomerListItemDto.cs`
- Create: `Repositories/Interfaces/ICustomerRepository.cs`, `Repositories/EfCore/CustomerEfRepository.cs`, `Repositories/EfCore/CustomerEfEntityRepository.cs`, `Repositories/Dapper/CustomerDapperRepository.cs`
- Create: `Services/Interfaces/ICustomerService.cs`, `Services/CustomerService.cs`, `Controllers/CustomersController.cs`
- Create: `benchmarks/Tourkit.Benchmarks/Program.cs`, `BenchmarkHost.cs`, `CustomerListBenchmarks.cs`
- Create: `sql/01-customers-list/*`
- Test: `tests/Tourkit.Api.Tests/CustomerListTests.cs`

**Interfaces:**
- Produces:
  - `CustomerListParameters : PagingParameters { string? Search; int? CustomerTypeId; }`
  - `record CustomerListItemDto(int Id, string? CustomerCode, string? FullName, string? PhoneNumber, string? Email, string? CustomerTypeName, string? CustomerSourceName, DateTime? CreatedAt)`
    - `CustomerTypeName` lấy từ `customer_type.ct_name`, `CustomerSourceName` từ `customer_source.ct_source`, `CreatedAt` từ `INS_DTTM`.
  - `interface ICustomerRepository { Task<PagedResponse<CustomerListItemDto>> GetListAsync(CustomerListParameters p, CancellationToken ct); }`. Task 6 sẽ thêm `GetDetailAsync`.
  - Keys:
    - `ef` (mặc định): projection bằng `Select`.
    - `ef-entity`: lấy cả entity kèm `Include(CustomerType, CustomerSource)` rồi mới map trong bộ nhớ. Đây là phương án "chậm" để so sánh.
    - `dapper`
  - `ICustomerService.GetListAsync(CustomerListParameters p, CancellationToken ct)`

- [ ] **Step 1: Viết test fail**, file `CustomerListTests.cs`:
  - `AllImpls_ReturnSameData`, chạy với nhiều bộ tham số qua `[Theory]`:
    - `(search:null, page:1)`
    - `(search:"09", page:1)`
    - `(search:"Nguyễn", page:2)`
    - `(customerTypeId:<một id có thật, lấy từ DB trong test>, page:1)`
  - `SearchByPhonePrefix_AllRowsStartWithPrefix`: `search="0912"`, mọi `PhoneNumber` hoặc `CustomerCode` hoặc `FullName` đều thỏa luật search.
  - `NoFilter_TotalCountIs36180`: `totalCount == 36180`.
  - `PageBeyondEnd_Returns200EmptyItems`: `page=99999` trả 200, `items` rỗng, `totalCount == 36180`. *(Review Focus 3)*
  - `PageSize101_Returns400ValidationProblem`: trả 400, content-type `application/problem+json`, có lỗi trên khóa `PageSize`.
  - `InvalidImpl_Returns400WithAllowedImpls`: `?impl=xyz` trả 400, `allowedImpls` gồm `ef`, `ef-entity`, `dapper`.
  - `Response_HasImplHeader`: `?impl=dapper` cho header `X-Impl: dapper`.
- [ ] **Step 2:** Chạy `dotnet test --filter CustomerListTests`. Kỳ vọng: FAIL.
- [ ] **Step 3:** Cài đặt. **Luật lọc, giống hệt ở mọi impl:**
  - `trash_status` không lọc.
  - Khi có `Search`, lấy dòng thỏa **một trong ba** điều kiện:
    - `phone_number LIKE @s + '%'`
    - `customer_code = @s`
    - `full_name LIKE '%' + @s + '%'`
  - Khi có `CustomerTypeId`: `customer_type_id = @id`.
  - Sắp xếp `ORDER BY id DESC`. Đếm `COUNT(*)` bằng một câu query riêng.
  - Dapper dùng `OFFSET/FETCH` và tham số `DbString` kiểu `nvarchar` cho `full_name`. Ghi chú trong code: dùng `varchar` cho `phone_number` để tránh implicit conversion. Đây là điểm cần đo trong `notes.md`.
- [ ] **Step 4:** Chạy `dotnet test --filter CustomerListTests`. Kỳ vọng: PASS.
- [ ] **Step 5:** Viết `sql/01-customers-list/`:
  - `query.sql`: bản SQL của Dapper.
  - `measure.sql`: chạy ba kiểu search và `COUNT`.
  - `index-up.sql`:
    - `DROP INDEX customers_index ON customers`
    - `CREATE INDEX IX_customers_phone_number ON customers(phone_number)`
    - `CREATE INDEX IX_customers_customer_code ON customers(customer_code)`
    - `CREATE INDEX IX_customers_customer_type_id ON customers(customer_type_id) INCLUDE(full_name, phone_number, email, customer_code, customer_source_id, INS_DTTM)`
  - `index-down.sql`: tạo lại `customers_index` **nguyên văn**, định nghĩa lấy từ `sql/00-baseline/notes.md`, và xóa ba index trên.
  - `notes.md`:
    - Vì sao `customers_index` vô dụng.
    - Vì sao `'%x%'` không seek được.
    - Phần phụ về bỏ dấu tiếng Việt: `COLLATE Vietnamese_CI_AI` mất seek, thay thế bằng computed column + index (spec 5.6c).
- [ ] **Step 6:** Chạy `measure.sql` trước và sau, ghi logical reads và CPU vào `notes.md`.
- [ ] **Step 7:** Tạo `BenchmarkHost` và `CustomerListBenchmarks`:
  - Tham số `[Params("ef","ef-entity","dapper")] Impl` × `[Params(null, "09", "Nguyễn")] Search`.
  - Chạy `dotnet run -c Release --project benchmarks/Tourkit.Benchmarks -- --filter *CustomerList*` rồi dán bảng kết quả vào `notes.md`.
- [ ] **Step 8:** Chạy `dotnet test` toàn bộ. Kỳ vọng: PASS.
- [ ] **Step 9:** Commit: `feat(lesson-1): customer list with ef/ef-entity/dapper and indexes`.

---

### Task 6: Bài 2 — Chi tiết khách hàng (`GET /api/customers/{id}`)

**Files:**
- Create: `Models/Responses/CustomerDetailDto.cs`, `CustomerBookingDto.cs`, `CustomerOrderDto.cs`
- Modify: `ICustomerRepository`, `ICustomerService`, `CustomersController`
- Create: `Repositories/EfCore/CustomerEfNaiveRepository.cs`, `CustomerEfIncludeRepository.cs`, `CustomerEfSplitRepository.cs`
- Modify: `CustomerEfRepository.cs` (key `ef`: projection cho cả list và detail), `CustomerEfEntityRepository.cs` (`GetDetailAsync` gọi lại bản `ef`), `CustomerDapperRepository.cs`
- Create: `sql/02-customer-detail/*`, `benchmarks/.../CustomerDetailBenchmarks.cs`
- Test: `tests/Tourkit.Api.Tests/CustomerDetailTests.cs`

**Interfaces:**
- Produces:
  - `record CustomerBookingDto(int Id, int? TourId, byte? BookingType, string TourKind, string? TourCode, string? TourTitle, DateTime? DepartureDate, DateTime? BookingDate, int? Quantity, decimal? PricePerSlot, byte? Status)`
    - `TourKind` là `"fit"` khi `BookingType == 2`, ngược lại là `"group"`.
    - `TourCode`, `TourTitle`, `DepartureDate` lấy từ `tour_samples` nếu là FIT, từ `tours` nếu không. Không khớp tour nào thì cả ba là `null`.
    - Sắp xếp `ORDER BY id DESC`.
  - `record CustomerOrderDto(int Id, int? TourId, decimal? TotalThuMoney, decimal? TotalChiMoney, int? Status, DateTime? CreatedAt)`. Sắp xếp `ORDER BY Id DESC`.
  - `record CustomerDetailDto(int Id, string? CustomerCode, string? FullName, string? PhoneNumber, string? Email, string? Address, DateTime? Birthday, string? CustomerTypeName, string? CustomerSourceName, IReadOnlyList<CustomerBookingDto> Bookings, IReadOnlyList<CustomerOrderDto> Orders)`
  - Thêm vào `ICustomerRepository`: `Task<CustomerDetailDto?> GetDetailAsync(int id, CancellationToken ct)`. Trả `null` khi không tồn tại.
  - Keys cho phương thức này. Cùng một interface nên cùng catalog; `GetListAsync` của các class mới gọi lại bản `ef`.
    - `ef-naive`: lấy customer, rồi lặp từng booking. Mỗi booking một query lấy tour, vào `TourSamples` hay `Tours` tùy `BookingType`. Đây là N+1 có chủ đích.
    - `ef` (mặc định, trong `CustomerEfRepository`): ba query projection.
      - Query 1: thông tin customer.
      - Query 2: bookings, gồm **hai left join có điều kiện loại**: `Tours` khi `BookingType != 2`, `TourSamples` khi `BookingType == 2`. Viết bằng LINQ `join … into g from x in g.DefaultIfEmpty()` với khóa ghép `new { Id = tc.TourId, IsFit = tc.BookingType == 2 }`, hoặc tương đương. Mỗi cột tour lấy bằng `fit ?? group`.
      - Query 3: orders.
    - `ef-include`: `Include(TourCustomers).Include(Orders)` trong một query (thấy rõ cartesian explosion). Sau đó tra tour **theo lô**: một query `TourSamples.Where(ids.Contains)` và một query `Tours.Where(ids.Contains)`, rồi ghép trong bộ nhớ theo loại.
    - `ef-split`: giống `ef-include` nhưng thêm `.AsSplitQuery()`.
    - `dapper`: `QueryMultiple` gồm 3 câu. Câu booking dùng `LEFT JOIN tours t ON t.id = tc.tour_id AND tc.booking_type <> 2` và `LEFT JOIN tour_samples s ON s.id = tc.tour_id AND tc.booking_type = 2`.
  - Cập nhật `allowedImpls` của Task 5 thành `ef`, `ef-entity`, `ef-naive`, `ef-include`, `ef-split`, `dapper`. Sửa test `InvalidImpl_...` của Task 5 cho khớp.

- [ ] **Step 1: Viết test fail**, file `CustomerDetailTests.cs`:
  - `AllImpls_ReturnSameDetail`, `[Theory]` với id `26`, `5`, `4`.
  - `Customer26_BookingsResolvedByKind`, chạy với **mọi** key. *(Review Focus 2)*
    - `Bookings.Count == 1354`, số `TourKind == "fit"` bằng **103**.
    - Số booking có `TourCode == null && TourTitle == null && DepartureDate == null` bằng **143** (mồ côi thật).
    - Với **14** booking FIT có `tour_id` cũng tồn tại trong `tours` (test lấy danh sách id này bằng Dapper), `TourCode` phải bằng `tour_samples.tour_code` (dạng `TOURFIT__…`), **không** bằng `tours.tour_code`.
  - `MissingCustomer_Returns404ProblemDetails`: `GET /api/customers/999999999` trả 404, `application/problem+json`.
  - `NonNumericId_Returns404`: `GET /api/customers/abc` trả 404, vì route constraint `{id:int}`.
- [ ] **Step 2:** Chạy `dotnet test --filter CustomerDetailTests`. Kỳ vọng: FAIL.
- [ ] **Step 3:** Cài đặt. Service trả `null` thì controller trả `NotFound()`, và ProblemDetails được sinh tự động.
- [ ] **Step 4:** Chạy test. Kỳ vọng: PASS.
- [ ] **Step 5:** Viết `sql/02-customer-detail/`:
  - `index-up.sql`: `CREATE INDEX IX_tour_customers_customer_id ON tour_customers(customer_id) INCLUDE(tour_id, booking_date, quantity, price_per_slot, status)` và `CREATE INDEX IX_Orders_Customer_Id ON Orders(Customer_Id) INCLUDE(Tour_Id, Total_Thu_Money, Total_Chi_Money, status, INS_DTTM)`.
  - `notes.md`:
    - Đếm số query EF log ra ở `ef-naive` với customer 26 (khoảng 1.356).
    - Hiện tượng cartesian explosion của `ef-include` so với `ef-split`.
    - **Polymorphic association:** vì sao EF không có navigation cho `tour_id`; bẫy "khớp nhầm id" khi quên điều kiện loại, minh họa bằng 14 booking của customer 26; cách thiết kế đúng nếu được làm lại (hai cột FK nullable, hoặc một bảng `tours` chung có cột loại).
- [ ] **Step 6:** Đo và benchmark: `[Params("ef-naive","ef","ef-include","ef-split","dapper")]` × `[Params(26, 4)] Id`. Ghi vào `notes.md`.
- [ ] **Step 7:** Commit: `feat(lesson-2): customer detail, N+1 vs include vs split vs dapper, polymorphic tour lookup`.

---

### Task 7: Bài 3 — Tìm tour (`GET /api/tours`)

**Files:**
- Create: `Models/Requests/DepartureRangeParameters.cs` (kèm `IValidatableObject`), `Models/Requests/TourSearchParameters.cs`, `Models/Responses/TourListItemDto.cs`, `Models/Responses/TourSampleListItemDto.cs`
- Create: `Repositories/Interfaces/ITourRepository.cs`, `Repositories/EfCore/TourEfRepository.cs`, `TourEfNonSargableRepository.cs`, `Repositories/Dapper/TourDapperRepository.cs`
- Create: `Repositories/Interfaces/ITourSampleRepository.cs`, `Repositories/EfCore/TourSampleEfRepository.cs`, `TourSampleEfNonSargableRepository.cs`, `Repositories/Dapper/TourSampleDapperRepository.cs`
- Create: `Services/Interfaces/ITourService.cs`, `Services/TourService.cs` (phục vụ cả hai tài nguyên), `Controllers/ToursController.cs`, `Controllers/TourSamplesController.cs` (route `api/tour-samples`)
- Create: `sql/03-tours-search/*`, `benchmarks/.../TourSearchBenchmarks.cs`
- Test: `tests/Tourkit.Api.Tests/TourSearchTests.cs`, `tests/Tourkit.Api.Tests/TourSampleSearchTests.cs`

**Interfaces:**
- Produces:
  - `DepartureRangeParameters : PagingParameters { DateTime? DepartureFrom; DateTime? DepartureTo; short? Status; }`. `Validate` trả lỗi trên `DepartureFrom` khi `DepartureFrom > DepartureTo`.
  - `TourSearchParameters : DepartureRangeParameters { byte? TourType; }`
  - `record TourListItemDto(int Id, string? TourCode, string? Title, DateTime? DepartureDate, DateTime? EndDate, short? Status, byte? TourType, int? AmountAdults, int? AmountChildren)`
  - `record TourSampleListItemDto(int Id, string? TourCode, string? Title, DateTime? DepartureDate, DateTime? EndDate, short? Status, short? NumberOfSlots, decimal? PricePerSlot)`. Hai trường cuối lấy từ `numer_of_slots` (tên cột gốc viết sai chính tả) và `price_per_slot`. Kiểu dữ liệu chính xác lấy theo scaffold.
  - `ITourRepository.SearchAsync(TourSearchParameters p, CancellationToken ct) : Task<PagedResponse<TourListItemDto>>`
  - `ITourSampleRepository.SearchAsync(DepartureRangeParameters p, CancellationToken ct) : Task<PagedResponse<TourSampleListItemDto>>`
  - Keys, giống nhau cho cả hai repository:
    - `ef` (mặc định), sargable: `departure_date >= @from AND departure_date < @to + 1 ngày`.
    - `ef-nonsargable`: `t.DepartureDate.Value.Date >= from.Date && ... <= to.Date`, EF dịch thành `CONVERT(date, ...)`.
    - `dapper`
  - Thứ tự: `ORDER BY departure_date DESC, id DESC`.
  - `to` tính **bao gồm cả ngày đó**.

- [ ] **Step 1: Viết test fail:**
  - `TourSearchTests.AllImpls_ReturnSameData`, `[Theory]` với:
    - `(2025-01-01, 2025-03-31, null, null)`
    - `(2026-06-01, 2026-06-30, status:101, null)`
    - `(null, null, null, tourType:3)`
  - `TourSampleSearchTests.AllImpls_ReturnSameData`, `[Theory]` với `(2025-01-01, 2025-12-31, null)`, `(2026-01-01, 2026-12-31, status:101)`.
  - `TourSampleSearch_ReadsTourSamplesTable`: `GET /api/tour-samples` không lọc trả `totalCount == 1959`; `GET /api/tours` không lọc trả `totalCount == 3252`. Mục đích là khẳng định hai tài nguyên đọc đúng bảng.
  - `DepartureToIsInclusive` (cho cả hai tài nguyên): mọi tour có `departure_date` thuộc ngày `to` (kể cả `23:59`) đều có trong kết quả.
  - `FromAfterTo_Returns400` (cho cả hai tài nguyên): trả 400 `ValidationProblemDetails`, có lỗi trên khóa `DepartureFrom`. *(Review Focus 5)*
- [ ] **Step 2:** Chạy, thấy FAIL.
- [ ] **Step 3:** Cài đặt.
- [ ] **Step 4:** Chạy, thấy PASS.
- [ ] **Step 5:** Viết `sql/03-tours-search/`:
  - `index-up.sql`: `CREATE INDEX IX_tours_departure_date ON tours(departure_date DESC, id DESC) INCLUDE(tour_code, end_date, status, tour_type, amount_adults, amount_children)`.
    Cột `title` là `nvarchar(max)` nên **không** INCLUDE. `notes.md` ghi lại đánh đổi này: key lookup chỉ cho `pageSize` dòng.
    Thêm `CREATE INDEX IX_tour_samples_departure_date ON tour_samples(departure_date DESC, id DESC) INCLUDE(tour_code, end_date, status, numer_of_slots, price_per_slot)`.
  - `index-down.sql`: xóa cả hai index.
  - `notes.md`: sargable và non-sargable trong execution plan; demo parameter sniffing (khoảng ngày hẹp và rộng) và `OPTION(RECOMPILE)`; vì sao `toursearch` và `IndexTourSample` (cả hai đều đứng đầu bằng `tour_code`) không dùng được.
- [ ] **Step 6:** Đo và benchmark: `[Params("ef","ef-nonsargable","dapper")]` × khoảng ngày 1 tháng và 12 tháng, cho `tours`. `tour_samples` chỉ đo SQL trong `notes.md`.
- [ ] **Step 7:** Commit: `feat(lesson-3): tour and FIT tour search, sargability and covering index`.

---

### Task 8: Bài 4 — Log hoạt động (`GET /api/activity-logs`)

**Files:**
- Create: `Models/Requests/ActivityLogParameters.cs` (kèm `IValidatableObject`), `Models/Responses/ActivityLogListItemDto.cs`
- Create: `Repositories/Interfaces/IActivityLogRepository.cs`, `Repositories/EfCore/ActivityLogEfRepository.cs`, `Repositories/Dapper/ActivityLogDapperRepository.cs`
- Create: `Services/...ActivityLogService.cs`, `Controllers/ActivityLogsController.cs`
- Create: `sql/04-activity-logs/*`, `benchmarks/.../ActivityLogBenchmarks.cs`
- Test: `tests/Tourkit.Api.Tests/ActivityLogTests.cs`

**Interfaces:**
- Produces:
  - `ActivityLogParameters : IValidatableObject { [Range(1,int.MaxValue)] int? Page; [Range(1,100)] int PageSize = 20; string? Impl; string? SubjectType; long? SubjectId; [Range(1,long.MaxValue)] long? AfterId; }`
    - Model này **không** kế thừa `PagingParameters`, vì `Page` phải là nullable.
    - Có cả `Page` lẫn `AfterId` thì lỗi validation trên `AfterId`.
    - Không có cả hai thì coi như `Page = 1`.
  - `record ActivityLogListItemDto(long Id, string? LogName, string? SubjectType, long? SubjectId, string? Event, string? CauserType, long? CauserId, DateTime? CreatedAt)`
    - **Không** lấy `description`, `properties`, `old_data`, `new_data`.
  - Repository có hai phương thức:
    - `GetPageAsync(ActivityLogParameters p, ct) : Task<PagedResponse<ActivityLogListItemDto>>`
    - `GetAfterAsync(ActivityLogParameters p, ct) : Task<CursorResponse<ActivityLogListItemDto>>`
    - Keyset: `WHERE id < @afterId ORDER BY id DESC`, `NextCursor` là `Id` cuối cùng, hoặc `null` khi trang ngắn hơn `pageSize`.
  - Keys: `ef` (mặc định), `ef-fullentity` (lấy cả entity rồi map, nên kéo theo các cột `nvarchar(max)`), `dapper`.
  - Controller: có `AfterId` thì gọi `GetAfterAsync`, ngược lại gọi `GetPageAsync`. Thứ tự luôn là `id DESC`.

- [ ] **Step 1: Viết test fail:**
  - `AllImpls_SamePage`, `[Theory]` với `(subjectType:"Orders", page:1)`, `(null, page:500)`.
  - `AllImpls_SameKeysetPage`: `(subjectType:"Orders", afterId: <id ở giữa bảng, lấy từ DB>)`.
  - `KeysetFirstPageEqualsOffsetFirstPage`: `afterId = long.MaxValue` cho ra cùng `items` với `page=1`.
  - `KeysetChain_NoGapsNoDuplicates`: đi 5 trang keyset liên tiếp, nối lại phải bằng 5 trang offset đầu tiên.
  - `PageAndAfterId_Returns400`: trả 400, lỗi trên `AfterId`. *(Review Focus 4)*
- [ ] **Step 2:** Chạy, thấy FAIL.
- [ ] **Step 3:** Cài đặt.
- [ ] **Step 4:** Chạy, thấy PASS.
- [ ] **Step 5:** Viết `sql/04-activity-logs/`:
  - `index-up.sql`: `CREATE INDEX IX_ActivityLogs_subject ON ActivityLogsNewVersion(subject_type, subject_id, id DESC) INCLUDE(log_name, event, causer_type, causer_id, created_at)`.
  - `notes.md`: so trang 1, trang 1.000 và trang cuối giữa offset và keyset (logical reads); chi phí đọc LOB của `ef-fullentity`.
- [ ] **Step 6:** Benchmark: `[Params("ef","ef-fullentity","dapper")]` × `{offset trang 1, offset trang 1000, keyset tương đương trang 1000}`.
- [ ] **Step 7:** Commit: `feat(lesson-4): activity logs offset vs keyset paging`.

---

### Task 9: Bài 5 — Thông báo (`GET` + `PATCH /api/users/{userId}/notifications`)

**Files:**
- Create: `Models/Requests/NotificationListParameters.cs`, `Models/Requests/UpdateNotificationsRequest.cs`, `Models/Responses/NotificationDto.cs`
- Create: `Repositories/Interfaces/INotificationRepository.cs`, `Repositories/EfCore/NotificationEfRepository.cs`, `NotificationEfLoopRepository.cs`, `Repositories/Dapper/NotificationDapperRepository.cs`
- Create: `Services/...NotificationService.cs`, `Controllers/NotificationsController.cs` (route `api/users/{userId:int}/notifications`)
- Create: `sql/05-notifications/*`, `benchmarks/.../NotificationBenchmarks.cs`
- Test: `tests/Tourkit.Api.Tests/NotificationTests.cs`

**Interfaces:**
- Produces:
  - `NotificationListParameters : PagingParameters { bool? IsRead; }`
  - `record UpdateNotificationsRequest([Required] bool? IsRead)`
  - `record NotificationDto(int Id, string? Content, int? TypeOfNotification, string? ReferenceCode, int? ReferenceId, bool IsRead, DateTime? CreatedAt)`. `IsRead` = cột `IsRead == 1`. Sắp xếp `ORDER BY INS_DTTM DESC, Id DESC`.
  - Repository:
    - `GetListAsync(int userId, NotificationListParameters p, ct) : Task<PagedResponse<NotificationDto>>`
    - `MarkAllAsync(int userId, bool isRead, ct) : Task<int>` (trả về số dòng đã cập nhật)
  - Keys:
    - `ef` (mặc định): `ExecuteUpdateAsync`.
    - `ef-loop`: tải entity có tracking (`AsTracking()`), sửa từng dòng rồi `SaveChangesAsync`.
    - `dapper`
    - Phần GET của `ef-loop` gọi lại bản `ef`.
  - Service: user không tồn tại trong `users` thì trả 404.
  - `PATCH` thành công trả **204**.
  - Bảng `NotificationOfEachUser` có trigger. Cấu hình `HasTrigger` ở Task 2 là bắt buộc để `ef-loop` không lỗi.

- [ ] **Step 1: Viết test fail:**
  - `AllImpls_SameList`, `[Theory]` với `(userId:1, isRead:null, page:1)`, `(80, false, 1)`.
  - `UnreadFilter_OnlyUnread`.
  - `MissingUser_Returns404`: `GET /api/users/999999/notifications` trả 404.
  - `Patch_EachImpl_MarksAllRead_Returns204`: `[Theory]` theo từng key.
    - Chọn user 80, lưu danh sách `Id` đang có `IsRead = 0`.
    - Gửi `PATCH ?impl=<key>` với body `{"isRead":true}`, kỳ vọng 204.
    - `GET ?isRead=false` trả `totalCount == 0`.
    - **Dọn dẹp** trong `finally`: Dapper `UPDATE ... SET IsRead = 0 WHERE Id IN @ids`.
  - `Patch_MissingBody_Returns400`.
- [ ] **Step 2:** Chạy, thấy FAIL.
- [ ] **Step 3:** Cài đặt.
- [ ] **Step 4:** Chạy, thấy PASS.
- [ ] **Step 5:** Viết `sql/05-notifications/`:
  - **Không** tạo index mới. `notes.md` phân tích vì sao `IX_NotificationOfEachUser_UserId_IsRead_Date` đã là index tốt (seek theo `UserId, IsRead`, cột `INS_DTTM` có sẵn thứ tự).
  - `index-up.sql`/`index-down.sql` chỉ chứa comment giải thích, để giữ cấu trúc đồng nhất giữa các bài.
  - Ghi nhận trigger `NotificationOfEachUser` chạy một lần mỗi câu lệnh (`ExecuteUpdate`) so với mỗi batch `SaveChanges`.
- [ ] **Step 6:** Benchmark PATCH với user 80 cho ba key. Mỗi lần lặp khôi phục `IsRead = 0` trong `[IterationSetup]`.
- [ ] **Step 7:** Commit: `feat(lesson-5): notifications, bulk update ef-loop vs ExecuteUpdate vs dapper`.

---

### Task 10: Bài 6 — Báo cáo doanh thu (`GET /api/reports/revenue`)

**Files:**
- Create: `Models/Requests/RevenueReportParameters.cs`, `Models/Responses/RevenueRowDto.cs`
- Create: `Repositories/Interfaces/IRevenueReportRepository.cs`, `Repositories/EfCore/RevenueEfLinqRepository.cs`, `RevenueEfSqlRepository.cs`, `RevenueEfStoredProcRepository.cs`, `Repositories/Dapper/RevenueDapperRepository.cs`
- Create: `Services/...ReportService.cs`, `Controllers/ReportsController.cs`
- Create: `sql/06-revenue-report/*` (gồm `sp-definition.md`), `benchmarks/.../RevenueBenchmarks.cs`
- Test: `tests/Tourkit.Api.Tests/RevenueReportTests.cs`

**Interfaces:**
- Produces:
  - `RevenueReportParameters { [Range(2000,2100)] int Year; [RegularExpression("^(month|seller)$")] string GroupBy = "month"; string? Impl; }`
  - `record RevenueRowDto(string Key, string? Label, decimal Revenue, int OrderCount)`
    - `groupBy=month`: `Key` là `"2025-01"` … `"2025-12"`, chỉ gồm các tháng có dữ liệu, `Label = null`.
    - `groupBy=seller`: `Key` là `user_id`, `Label` là `users.full_name`.
    - Sắp xếp theo `Key` tăng dần.
  - `IRevenueReportRepository.GetAsync(int year, string groupBy, ct) : Task<IReadOnlyList<RevenueRowDto>>`
  - Keys: `ef` (LINQ `GroupBy`, mặc định), `ef-sql` (`Database.SqlQuery<RevenueRowDto>`), `dapper`, `sp` (gọi `usp_ThongKeDoanhThu_v2`).

- [ ] **Step 1: Đọc SP.** Chạy `sp_helptext 'usp_ThongKeDoanhThu_v2'`. Ghi vào `sql/06-revenue-report/sp-definition.md`: tham số, bảng nguồn, cột ngày quyết định tháng, cách gán doanh thu cho sale, các điều kiện lọc.
  Từ đó chọn **một** trong hai nhánh (spec 5.6e) và ghi lý do vào file:
  - **Nhánh A:** định nghĩa của SP tái hiện được bằng LINQ. `ef`, `ef-sql`, `dapper` cài theo đúng định nghĩa đó. Key `sp` nằm trong test so khớp.
  - **Nhánh B (dự phòng):** dùng định nghĩa `Revenue = SUM(Orders.Total_Thu_Money)`, `OrderCount = COUNT(*)`, tháng tính theo `Orders.INS_DTTM`.
    - `seller`: nhóm theo `Orders.INS_UID` (người tạo đơn), `LEFT JOIN users` để lấy `full_name`. **Không** dùng `tour_sellers`, vì bảng đó chỉ gắn với tour FIT (spec §3). Ghi rõ điều này trong `notes.md`.
    - Key `sp` bị **loại** khỏi `ImplAssert` và chỉ được benchmark.
    - `sp` map kết quả của SP sang `RevenueRowDto` theo cách tốt nhất có thể. Nếu SP không có tham số theo năm hoặc không trả dạng nhóm phù hợp, key `sp` chỉ hỗ trợ `groupBy=month`. Với `groupBy=seller`, gọi `sp` trả 400 ProblemDetails `"impl 'sp' does not support groupBy=seller"`.
- [ ] **Step 2: Viết test fail:**
  - `AllImpls_SameRows`, `[Theory]` với `(2025, "month")`, `(2025, "seller")`, `(2026, "month")`. Tập key so khớp theo nhánh đã chọn ở Step 1.
  - `Month2025_SumEqualsDirectSql`: tổng `Revenue` cả năm bằng một câu SQL độc lập, viết thẳng trong test theo định nghĩa đã chọn.
  - `InvalidGroupBy_Returns400`, `YearOutOfRange_Returns400`.
- [ ] **Step 3:** Chạy, thấy FAIL.
- [ ] **Step 4:** Cài đặt. Ghi chú trong code `ef`: câu SQL EF sinh cho `GroupBy` theo `(Year, Month)`.
- [ ] **Step 5:** Chạy, thấy PASS.
- [ ] **Step 6:** Viết `sql/06-revenue-report/`:
  - `index-up.sql`: `CREATE INDEX IX_Orders_INS_DTTM ON Orders(INS_DTTM) INCLUDE(Total_Thu_Money, Tour_Id)` và `CREATE INDEX IX_tour_sellers_tour_id_user_id ON tour_sellers(tour_id) INCLUDE(user_id)`. Index thứ hai chỉ tạo nếu index sẵn có `tour_sellers_index` không đủ; kiểm tra bằng execution plan và ghi kết luận.
  - `notes.md`: khi nào LINQ `GroupBy` dịch tốt, khi nào nên viết SQL thô.
- [ ] **Step 7:** Benchmark 4 key với `groupBy=month`, năm 2025.
- [ ] **Step 8:** Commit: `feat(lesson-6): revenue report linq vs raw sql vs dapper vs stored procedure`.

---

### Task 11: Bài 7 — Tour user đang theo dõi (`GET /api/users/{userId}/followed-tours`)

> Phạm vi: chỉ bảng `tours`. `tour_samples` cũng có cột `IdsNguoiTheoDoi` nhưng nằm ngoài bài này. Ghi chú điều này trong `notes.md`.

**Files:**
- Create: `Repositories/Interfaces/IFollowedTourRepository.cs`, `Repositories/EfCore/FollowedTourEfLikeRepository.cs`, `FollowedTourEfSplitRepository.cs`, `Repositories/Dapper/FollowedTourDapperLikeRepository.cs`, `FollowedTourDapperSplitRepository.cs`
- Create: `Services/...FollowedTourService.cs`, `Controllers/FollowedToursController.cs` (route `api/users/{userId:int}/followed-tours`)
- Create: `sql/07-followed-tours/*`, `benchmarks/.../FollowedTourBenchmarks.cs`
- Test: `tests/Tourkit.Api.Tests/FollowedTourTests.cs`

**Interfaces:**
- Consumes: `TourListItemDto` (Task 7), `PagingParameters`.
- Produces:
  - `IFollowedTourRepository.GetAsync(int userId, PagingParameters p, ct) : Task<PagedResponse<TourListItemDto>>`. Sắp xếp `ORDER BY departure_date DESC, id DESC`.
  - Keys:
    - `ef-like` (mặc định): `EF.Functions.Like("," + t.IdsNguoiTheoDoi + ",", "%," + userId + ",%")`.
    - `ef-split`: `FromSql` với `CROSS APPLY STRING_SPLIT(IdsNguoiTheoDoi, ',')` và `TRY_CAST(value AS int) = @userId`, rồi `.Select(...)`.
    - `dapper-like`, `dapper-split`
  - Luật chung: bỏ khoảng trắng quanh mỗi ID bằng `TRIM` ở bản split, và `REPLACE(IdsNguoiTheoDoi,' ','')` ở bản like.
  - User không tồn tại trả 404.

- [ ] **Step 1: Viết test fail:**
  - `AllImpls_SameData`, `[Theory]` với user `1`, `80`, `49`.
  - `User1_DoesNotMatchUser10Or11`: mọi tour trả về cho user 1 đều có `1` là **một phần tử nguyên vẹn** của danh sách ID. Kiểm tra bằng cách lấy `IdsNguoiTheoDoi` qua Dapper rồi `Split(',')` trong C#. *(Review Focus 1)*
  - `User1_TotalCount_EqualsCSharpSplitCount`: so với số đếm tính bằng `Split` trong C# trên toàn bảng (khoảng 1.191).
  - `MissingUser_Returns404`.
- [ ] **Step 2:** Chạy, thấy FAIL.
- [ ] **Step 3:** Cài đặt.
- [ ] **Step 4:** Chạy, thấy PASS.
- [ ] **Step 5:** Viết `sql/07-followed-tours/`:
  - `index-up.sql`: tạo bảng chuẩn hóa `tour_followers(tour_id int, user_id int, PRIMARY KEY(user_id, tour_id))`, nạp dữ liệu từ `STRING_SPLIT`, và tạo `CREATE INDEX IX_tour_followers_tour_id ON tour_followers(tour_id)`.
  - `index-down.sql`: `DROP TABLE tour_followers`.
  - `notes.md`: đo ba cách LIKE, STRING_SPLIT và bảng chuẩn hóa (chỉ ở mức SQL, không thêm impl API); vì sao không thể đánh index cho LIKE `'%,x,%'`.
  - Ghi rõ: bảng `tour_followers` là minh họa. Nó **không** được đồng bộ khi `tours` thay đổi.
- [ ] **Step 6:** Benchmark 4 key với user 1.
- [ ] **Step 7:** Commit: `feat(lesson-7): followed tours, comma-separated id anti-pattern`.

---

### Task 12: Bài 8 — Tạo booking (`POST /api/bookings`, `GET /api/bookings/{id}`)

**Files:**
- Create: `Models/Requests/CreateBookingRequest.cs`, `Models/Responses/BookingDto.cs`
- Create: `Repositories/Interfaces/IBookingRepository.cs`, `Repositories/EfCore/BookingEfRepository.cs`, `Repositories/Dapper/BookingDapperRepository.cs`
- Create: `Services/...BookingService.cs`, `Controllers/BookingsController.cs`
- Create: `sql/08-create-booking/notes.md` (gồm phần phân tích trigger), `benchmarks/.../BookingBenchmarks.cs`
- Test: `tests/Tourkit.Api.Tests/BookingTests.cs`

**Interfaces:**
- Produces:
  - `CreateBookingRequest`:
    - `[Required, RegularExpression("^(group|fit)$")] string TourKind`
    - `[Range(1,int.MaxValue)] int TourId`
    - `[Range(1,int.MaxValue)] int CustomerId`
    - `[Range(1,1000)] int Quantity`
    - `[Range(0, 999999999999)] decimal PricePerSlot`
    - `string? Note`
    - `[Range(1,int.MaxValue)] int CreatedByUserId`
  - `record BookingDto(int Id, string TourKind, byte BookingType, int TourId, int CustomerId, int Quantity, decimal PricePerSlot, int OrderId, decimal TotalThuMoney, DateTime CreatedAt)`
  - `IBookingRepository`:
    - `Task<BookingDto> CreateAsync(CreateBookingRequest r, byte bookingType, ct)`
    - `Task<BookingDto?> GetAsync(int id, ct)`
    - `Task<byte?> GetTourTypeAsync(string tourKind, int tourId, ct)`: với `fit`, đọc `tour_samples.tour_type`; với `group`, đọc `tours.tour_type`. Trả `null` khi không tồn tại.
    - `Task<bool> CustomerExistsAsync(int id, ct)`
  - Keys: `ef` (mặc định), `dapper`.
  - Service:
    - Gọi `GetTourTypeAsync`, trả `null` thì 404.
    - Nếu `tourKind = "group"` mà `tour_type == 2` thì trả 400. Tình huống này dữ liệu hiện tại chưa có, nhưng vẫn chặn để giữ luật loại.
    - Truyền `bookingType = tour_type` xuống repository.
  - Ghi trong **một transaction**: chèn một dòng `tour_customers` và một dòng `Orders`.
    - `tour_customers`: `booking_type = bookingType`, `is_main_contact = 1`, `booking_date = INS_DTTM = GETDATE()`, `INS_UID = CreatedByUserId`, `status = 1`.
    - `Orders`: `Tour_Id`, `Customer_Id`, `Booking_type = bookingType`, `Total_Thu_Money = Quantity * PricePerSlot`, `status = 1`, `INS_UID`, `INS_DTTM`.
    - Giá trị `status` là quyết định của Claude. Nếu Step 1 cho thấy trigger hay dữ liệu hiện có dùng quy ước khác, sửa theo quy ước thật rồi ghi lại.
  - `BookingDto.Id` là `tour_customers.id`. `GET /api/bookings/{id}` đọc `tour_customers`, ghép với `Orders` cùng `(Tour_Id, Customer_Id, Booking_type)` có `Id` lớn nhất.
  - Service: tour hoặc customer không tồn tại trả **404** ProblemDetails, kèm `detail` nêu cái nào thiếu.
  - Controller: `CreatedAtAction(nameof(GetById), new { id }, dto)`.

- [ ] **Step 1: Phân tích trigger.**
  - Chạy `sp_helptext` cho `trg_InsertNotificationAfterInsertTourCustomers`, `trg_tour_customers_Change`, `trg_Orders_Change` và mọi trigger khác trên hai bảng này.
  - Ghi vào `notes.md`: mỗi trigger làm gì, cột nào nó đọc (phải có giá trị), bảng nào nó ghi.
  - Điều chỉnh danh sách cột bắt buộc ở trên nếu cần.
- [ ] **Step 2: Viết test fail.** Mọi test POST dọn dẹp trong `finally`: `DELETE FROM Orders WHERE Id = @orderId; DELETE FROM tour_customers WHERE id = @id`.
  - `Create_EachImpl_Returns201WithLocation`, `[Theory]` theo key × `tourKind` (`group` với một id có trong `tours`, `fit` với một id có trong `tour_samples`; test lấy id bằng Dapper):
    - `BookingType` trả về bằng `tour_type` của tour đó. Riêng `fit` luôn là 2.
    - Status 201.
    - `Location` kết thúc bằng `/api/bookings/{id}`.
    - Body có `TotalThuMoney == Quantity * PricePerSlot`.
    - `GET Location` trả 200 cùng dữ liệu.
  - `Create_EachImpl_WritesBothRowsAtomically`: sau khi tạo, tồn tại đúng một `tour_customers` và một `Orders` mới, cùng tour/customer.
  - `Create_MissingTour_Returns404`, `Create_MissingCustomer_Returns404`: không có dòng nào được ghi (so số dòng trước và sau).
  - `Create_FitWithIdOnlyInTours_Returns404`: `tourKind = "fit"` cùng một id có trong `tours` nhưng **không** có trong `tour_samples` (ví dụ id lớn hơn 6961). Kết quả 404, chứng minh service tìm tour đúng bảng.
  - `Create_InvalidTourKind_Returns400`: `tourKind = "abc"`.
  - `Create_InvalidQuantity_Returns400`: `quantity: 0`.
  - `Get_Missing_Returns404`.
- [ ] **Step 3:** Chạy, thấy FAIL.
- [ ] **Step 4:** Cài đặt.
  - EF: `await using var tx = await db.Database.BeginTransactionAsync()`, thêm hai entity, `SaveChangesAsync`, `CommitAsync`. Hai entity được tracking vì DbContext mặc định NoTracking, nên dùng `Add` tường minh.
  - Dapper: một `SqlConnection`, `BeginTransaction`, hai câu `INSERT ... ; SELECT CAST(SCOPE_IDENTITY() AS int)`, rồi `Commit`.
    Ghi chú trong code: **không** dùng `OUTPUT INSERTED.id`, vì bảng có trigger; đây cũng là lỗi EF tránh được nhờ `HasTrigger`.
- [ ] **Step 5:** Chạy, thấy PASS.
- [ ] **Step 6:** Benchmark tạo booking cho `ef` và `dapper`, kèm `[IterationCleanup]` xóa các dòng đã tạo. Ghi vào `notes.md` chi phí của trigger, đo bằng `STATISTICS TIME` một lệnh INSERT chạy tay.
- [ ] **Step 7:** Commit: `feat(lesson-8): create booking in transaction, triggers with ef and dapper`.

---

### Task 13 (tùy chọn): Bài 9 — EF nâng cao

**Files:**
- Create: `Repositories/EfCore/CustomerEfCompiledRepository.cs` (key `ef-compiled`)
- Modify: `Extensions/ServiceCollectionExtensions.cs` (thêm tùy chọn `usePooling`)
- Create: `sql/09-ef-advanced/notes.md`, `benchmarks/.../EfAdvancedBenchmarks.cs`
- Test: thêm `ef-compiled` vào `CustomerListTests.AllImpls_ReturnSameData`. Test này tự bao phủ, vì `ImplAssert` duyệt toàn bộ catalog.

**Interfaces:**
- Consumes: `ICustomerRepository` (Task 5–6).
- Produces:
  - Key `ef-compiled`: `EF.CompileAsyncQuery` cho `GetListAsync`. Khi không có `Search` và không có `CustomerTypeId`, `GetDetailAsync` gọi lại bản `ef`.
  - `AddTourkitData(..., bool usePooling = false)`: khi `true` thì dùng `AddDbContextPool`.

- [ ] **Step 1:** Thêm key và chạy `dotnet test --filter CustomerListTests`. Kỳ vọng: test so khớp FAIL cho đến khi cài đặt xong, sau đó PASS.
- [ ] **Step 2:** Benchmark `ef`, `ef-compiled`, `dapper`, có và không có pooling. Ghi `notes.md`.
- [ ] **Step 3:** Commit: `feat(lesson-9): compiled queries and DbContext pooling`.
