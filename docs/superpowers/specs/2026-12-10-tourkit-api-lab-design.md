# Tourkit API Lab — Thiết kế

Ngày: 2026-12-10
Trạng thái: đã duyệt (2026-12-10)

## 1. Mục đích và lý do

Người dùng muốn **học** ba thứ trên một database thật đã có sẵn (`DemoStaging222`, CRM quản lý tour du lịch):

1. Xây dựng Web API bằng .NET.
2. Viết query đúng và hiệu quả.
3. Đo và tối ưu hiệu năng query.

Phương pháp học được chọn: **so sánh EF Core và Dapper trên cùng một bài toán**. Hai bản cài đặt đặt cạnh nhau, trả về cùng một kết quả, và có thể đo được.

Đây là dự án học, không phải sản phẩm. Ưu tiên số một là **nhìn thấy rõ sự khác biệt** giữa các cách viết, kèm số liệu đo trước và sau khi tối ưu.

## 2. Mục tiêu / Không làm / Thất bại nếu…

**Mục tiêu**
- Một Web API chạy được, có giao diện thử API (OpenAPI + Swagger UI).
- Mỗi tính năng có hai cài đặt, EF Core và Dapper, sau cùng một interface. Chọn cài đặt qua query string `?impl=ef|dapper`.
- Có project BenchmarkDotNet để đo EF và Dapper, cũng như trước và sau khi tối ưu.
- Có thư mục `sql/` chứa, cho từng bài học: query gốc, script đo (`STATISTICS IO/TIME`), script tạo index và gỡ index, và ghi chú kết quả.
- Có test tích hợp khẳng định EF và Dapper trả về **cùng dữ liệu** cho mỗi endpoint, để phép so sánh công bằng.

**Không làm**
- Đăng nhập/phân quyền, frontend, triển khai lên server.
- CRUD cho toàn bộ 127 bảng. Chỉ làm khoảng 10 bảng lõi.
- Clean Architecture nhiều tầng. Người dùng đã chọn bố cục đơn giản, xem mục 4.
- EF Core Migrations. Đây là DB-first và **không bao giờ** chạy migration vào DB.

**Coi là thất bại nếu, dù code vẫn chạy**
- Phép so sánh không công bằng: hai bản cài đặt lấy khác cột, khác số dòng hoặc khác logic mà không ghi rõ.
- API trả cột `users.Password`, `PasswordApp`, `PasswordAppCcall` ra ngoài.
- Tối ưu mà không có số liệu trước/sau, hoặc không gỡ được thay đổi để đo lại.
- Code bị trừu tượng hóa quá mức, khiến người học không đọc được câu SQL/LINQ ngay trong một file.

## 3. Ràng buộc và hiện trạng

- **SQL Server 2022 Developer** chạy tại `localhost`, dùng Windows Authentication. Connection string:
  `Server=localhost;Database=DemoStaging222;Trusted_Connection=True;TrustServerCertificate=True`
- **.NET SDK 9** đã cài (có cả SDK 7). Dùng **.NET 9**.
- **DemoStaging222 là bản sao dùng một lần.** Người dùng xác nhận không dùng DB này ở dự án nào, nên được phép sửa trực tiếp (thêm/xóa index, ghi dữ liệu).
- Thư mục `API_Tourkit` hiện trống và chưa là git repo.

**Đặc điểm DB ảnh hưởng tới thiết kế** (đã khảo sát):
- 127 bảng, 205 stored procedure, 106 trigger, nhưng **chỉ có 18 khóa ngoại**. Quan hệ giữa các bảng lõi (`Orders.Customer_Id`, `tour_customers.tour_id`, …) không có FK.
  - Khi scaffold, EF sẽ không sinh navigation property. Phải khai báo quan hệ bằng tay trong Fluent API.
- **Hai loại tour, hai bảng (polymorphic association).** Người dùng xác nhận nghiệp vụ, và các stored procedure thật cũng nối theo đúng luật này.
  - `tours`: tour đoàn và các loại khác, `tour_type` ≠ 2, gồm 3.252 dòng.
  - `tour_samples`: **tour FIT** (tour lẻ), mã dạng `TOURFIT__…`, `tour_type = 2`, gồm 1.959 dòng.
  - Ba cột `tour_customers.tour_id`, `Orders.Tour_Id`, `tour_itineraries.tour_id` trỏ tới **một trong hai bảng**, tùy cột loại đi kèm (`booking_type`/`Booking_type`/`tourType`): loại 2 → `tour_samples`, loại khác → `tours`.
    - Stored procedure thật nối theo kiểu `ON tc.tour_id = t.id AND tc.booking_type = t.tour_type`.
  - `tour_sellers` (không có cột loại) chỉ gắn với `tour_samples`.
  - **Id của hai bảng trùng dải nhau** (`tours` 1–19147, `tour_samples` 1–6961). Nối mà thiếu điều kiện loại vẫn ra kết quả nhưng là **sai tour**: 242 booking FIT khớp nhầm vào một tour đoàn.
  - EF không biểu diễn được loại quan hệ này bằng navigation. Mọi chỗ lấy tour phải viết phép nối có điều kiện loại, ở cả EF lẫn Dapper.
- **Có dữ liệu mồ côi:** 1.959 `Orders` trỏ tới customer không tồn tại; 625 `tour_customers` không khớp với tour nào khi nối đúng theo loại.
  - Mọi query nối bảng phải chọn rõ INNER hay LEFT JOIN, và EF/Dapper phải chọn giống nhau.
- **Hầu hết các bảng có trigger.** EF Core 7+ dùng `OUTPUT` khi ghi, và cách này lỗi trên bảng có trigger.
  - Mọi entity được ghi phải khai báo `ToTable(t => t.HasTrigger("..."))`.
- **Bảng lớn, phù hợp để thấy chậm.** Số dòng dưới đây đếm bằng `COUNT(*)`. Bản khảo sát đầu bị nhân ba số dòng ở các bảng có cột LOB, nay đã sửa.
  - `ActivityLogsNewVersion`: 108.998 dòng, 543 MB, có nhiều cột `nvarchar(max)`/`text`, chỉ có PK.
  - `tour_sellers`: 121.798 dòng.
  - `NotificationOfEachUser`: 60.945 dòng.
  - `customers`: 36.180 dòng, 45 cột.
- **Index hiện có kém hiệu quả:**
  - `customers_index` có 14 cột khóa, đứng đầu là `phone_number`.
  - `tours.toursearch` đứng đầu là `tour_code`.
  - `Orders_index` có 7 cột khóa.
  - `tour_customers` không có index nào bắt đầu bằng `customer_id`.
- **Anti-pattern:**
  - ID lưu thành chuỗi phân tách bằng dấu phẩy: `IdsNguoiTheoDoi`, `ManagerIds`.
  - JSON lưu trong `nvarchar(max)`: `dataServices`.
  - Tên cột lẫn tiếng Việt và tiếng Anh, không nhất quán hoa/thường.

## 4. Các cách đã cân nhắc

| Cách | Mô tả | Đánh đổi |
|---|---|---|
| **A. Một API, chia theo tính năng, mỗi tính năng có 2 cài đặt** ✅ | `Features/<X>/` gồm interface, bản EF, bản Dapper và controller. Thêm project benchmark và thư mục `sql/`. | Thấy hai cách viết cạnh nhau, ít lớp trung gian. Không giống kiến trúc doanh nghiệp đầy đủ. |
| B. Clean Architecture (4 project) | Repository interface ở tầng Application, cài đặt 2 lần ở Infrastructure. | Giống dự án công ty, nhưng câu query bị chìm sau nhiều lớp, đi ngược mục tiêu so sánh. |
| C. Chỉ có console + BenchmarkDotNet | Không có API. | Bỏ mất mục tiêu học xây dựng API. Loại. |

**Người dùng chọn A.**

Khi duyệt, người dùng thêm yêu cầu: **cấu trúc phải theo chuẩn REST API và quen thuộc**. Vì vậy bố cục A được giữ (một project API, EF và Dapper đặt cạnh nhau), nhưng tổ chức thư mục theo kiểu phân tầng quen thuộc: Controllers → Services → Repositories. Không tổ chức theo thư mục `Features/` (vertical slice).

## 5. Thiết kế

### 5.1 Cấu trúc solution
```
API_Tourkit/
├─ Tourkit.sln
├─ src/Tourkit.Api/
│   ├─ Program.cs
│   ├─ appsettings.json / appsettings.Development.json   # ConnectionStrings:Tourkit
│   ├─ Controllers/                    # CustomersController, ToursController, ActivityLogsController,
│   │                                  # NotificationsController, ReportsController, BookingsController
│   ├─ Services/
│   │   ├─ Interfaces/                 # ICustomerService, ...
│   │   └─ CustomerService.cs ...      # validate nghiệp vụ, chọn repository theo impl, map kết quả
│   ├─ Repositories/
│   │   ├─ Interfaces/                 # ICustomerRepository, ...
│   │   ├─ EfCore/                     # CustomerEfRepository.cs, CustomerEfNaiveRepository.cs, ...
│   │   └─ Dapper/                     # CustomerDapperRepository.cs, ...
│   ├─ Data/
│   │   ├─ TourkitDbContext.cs         # scaffold các bảng lõi, KHÔNG migration
│   │   ├─ Entities/                   # entity sinh từ scaffold
│   │   ├─ Configurations/             # Fluent API: quan hệ không-FK, HasTrigger
│   │   └─ SqlConnectionFactory.cs     # cho Dapper
│   ├─ Models/
│   │   ├─ Requests/                   # CustomerQueryParameters, CreateBookingRequest, ...
│   │   └─ Responses/                  # CustomerDto, CustomerDetailDto, PagedResponse<T>, ...
│   ├─ Middlewares/                    # ExceptionHandling (→ ProblemDetails), RequestTiming (X-Elapsed-Ms)
│   ├─ Extensions/                     # ServiceCollectionExtensions: đăng ký DI cho repository/service
│   └─ Common/                         # ImplKeys, hằng số
├─ tests/Tourkit.Api.Tests/            # xUnit, test tích hợp trên DB thật: mọi impl trả cùng dữ liệu
├─ benchmarks/Tourkit.Benchmarks/      # BenchmarkDotNet, tham chiếu Tourkit.Api, gọi thẳng repository
└─ sql/
    ├─ 00-baseline/                    # backup, restore, thống kê index ban đầu
    └─ NN-<bai-hoc>/  query.sql, measure.sql, index-up.sql, index-down.sql, notes.md
```

**Luồng gọi:** Controller → Service → Repository (EF hoặc Dapper).
- **Controller:** chỉ làm việc với HTTP. Nhận request, trả mã trạng thái.
- **Service:** kiểm tra nghiệp vụ (ví dụ tour/customer có tồn tại không) và chọn đúng repository theo `impl`.
- **Repository:** chứa query. Mỗi phương án là một class riêng, nên câu SQL/LINQ của từng cách viết đọc trọn trong một file.

### 5.1b Quy ước REST API
- **Route:** danh từ số nhiều, chữ thường, nối bằng gạch ngang. Tài nguyên con lồng một cấp.

| Bài | Method & Route | Thành công | Lỗi |
|---|---|---|---|
| 1 | `GET /api/customers?search=&customerTypeId=&page=1&pageSize=20` | 200 + `PagedResponse` | 400 |
| 2 | `GET /api/customers/{id}` | 200 + chi tiết kèm bookings, orders | 404 |
| 3 | `GET /api/tours?departureFrom=&departureTo=&status=&tourType=&page=&pageSize=` (tour đoàn và loại khác) | 200 | 400 |
| 3 | `GET /api/tour-samples?departureFrom=&departureTo=&status=&page=&pageSize=` (tour FIT) | 200 | 400 |
| 4 | `GET /api/activity-logs?subjectType=&subjectId=&page=` (offset) hoặc `&afterId=` (keyset) | 200 | 400 |
| 5 | `GET /api/users/{userId}/notifications?isRead=&page=` | 200 | 404 |
| 5 | `PATCH /api/users/{userId}/notifications` body `{ "isRead": true }` (đánh dấu tất cả đã đọc) | 204 | 404 |
| 6 | `GET /api/reports/revenue?year=2025&groupBy=month\|seller` | 200 | 400 |
| 7 | `GET /api/users/{userId}/followed-tours` | 200 | 404 |
| 8 | `POST /api/bookings` | 201 + header `Location: /api/bookings/{id}` | 400, 404 (tour/customer không tồn tại) |
| 8 | `GET /api/bookings/{id}` | 200 | 404 |

- **Mã trạng thái:**
  - 200 khi đọc thành công, 201 khi tạo mới (dùng `CreatedAtAction`), 204 khi cập nhật không trả nội dung.
  - 400 khi dữ liệu vào sai, 404 khi không tìm thấy, 500 khi có lỗi không lường trước.
- **Lỗi:** luôn trả theo chuẩn **ProblemDetails** (RFC 9457, `application/problem+json`).
  - Dùng `AddProblemDetails()` và một exception handler, không tự định nghĩa format lỗi riêng.
  - Lỗi validation dùng `ValidationProblemDetails`, cái mà `[ApiController]` tự trả về.
- **Response thành công:** trả thẳng tài nguyên, không bọc thêm `{ success, data, message }`.
  - Danh sách trả `PagedResponse<T>` gồm `items`, `page`, `pageSize`, `totalCount`, `totalPages`.
  - Keyset trả `CursorResponse<T>` gồm `items`, `nextCursor`.
- **Validation:** dùng DataAnnotations (`[Range]`, `[Required]`, …) trên các model request. Ví dụ `pageSize` phải từ 1 đến 100.
- **JSON:** camelCase, là mặc định của System.Text.Json.
- **Chọn phương án truy vấn:** dùng query param `?impl=` cho mọi endpoint.
  - Đây là tham số phục vụ việc học, không thuộc tài nguyên. Chọn query param vì Swagger UI hiển thị và nhập rất tiện.
  - Mỗi endpoint khai báo danh sách giá trị hợp lệ. Giá trị không hợp lệ trả 400.
- **Không làm versioning** (`/api/v1`) để giữ đơn giản. Có thể thêm sau. _(Quyết định của Claude)_

### 5.2 Các quyết định kỹ thuật
- **Controller-based API** (`[ApiController]`), không dùng Minimal API. Lý do: phổ biến trong tài liệu và dự án tại VN. _(Quyết định của Claude)_
- **Chọn cài đặt EF/Dapper:**
  - Dùng keyed services của .NET 8+: `AddKeyedScoped<ICustomerRepository, CustomerEfRepository>("ef")`.
  - Service nhận giá trị `impl` từ controller (mặc định `ef`) và resolve repository tương ứng qua `IServiceProvider.GetRequiredKeyedService`.
  - Response có header `X-Impl` và `X-Elapsed-Ms`.
- **EF Core 9** (`Microsoft.EntityFrameworkCore.SqlServer`):
  - Scaffold bằng `dotnet ef dbcontext scaffold` với `--table` cho các bảng lõi.
  - Đặt query mặc định là `AsNoTracking` cho phần đọc.
  - Bật log SQL ra console (`LogTo` / `EnableSensitiveDataLogging` ở Development) để người học thấy câu SQL EF sinh ra.
- **Dapper + Microsoft.Data.SqlClient:**
  - Viết SQL tay trong file cài đặt, dạng hằng chuỗi để dễ đọc.
  - Log câu SQL và tham số ra console qua một wrapper mỏng, để ngang hàng với EF.
- **OpenAPI:** `Microsoft.AspNetCore.OpenApi` (có sẵn trong .NET 9) sinh `/openapi/v1.json`. Giao diện thử API là **Swagger UI** (gói `Swashbuckle.AspNetCore.SwaggerUI`, trỏ vào `/openapi/v1.json`). _(Người dùng chọn, vì đã quen Swagger)_
- **DTO:** mọi endpoint trả DTO, không trả entity. Đây là cách bảo đảm không lộ cột mật khẩu.
- **Phân trang:**
  - `PagedResult<T>` cho offset paging (`page`, `pageSize`, `total`).
  - Cursor result cho keyset paging (`afterId`, `pageSize`).
- **Bảng lõi cần scaffold:** `tours`, `tour_samples`, `tour_customers`, `tour_sellers`, `customers`, `customer_type`, `customer_source`, `Orders`, `Order_Chi`, `providers`, `users`, `ActivityLogsNewVersion`, `NotificationOfEachUser`, `N_ReceiptVoucher`, `N_PaymentVoucher`.
  - Builder được thêm bảng nếu bài học cần.
- **An toàn khi sửa DB:**
  - Trước bài học đầu tiên, chạy `BACKUP DATABASE` ra một file `.bak` để có thể khôi phục toàn bộ. _(Quyết định của Claude. DB là bản sao dùng một lần, nhưng bản backup giúp lặp lại phép đo từ trạng thái gốc.)_
  - Mỗi thay đổi index phải có cả `index-up.sql` và `index-down.sql`.

### 5.3 Lộ trình bài học
Mỗi bài gồm: endpoint, bản EF, bản Dapper, test so khớp, benchmark, và `sql/NN-*/notes.md` ghi kết quả đo trước/sau. Làm tuần tự, bài sau dựa trên bài trước.

Route chính xác của từng bài xem ở mục 5.1b. Cột "Endpoint" dưới đây chỉ để tham khảo nhanh.

| # | Bài học | Endpoint (gợi ý) | Kiến thức chính |
|---|---|---|---|
| 1 | Danh sách khách hàng, phân trang, lọc | `GET /api/customers?search=&typeId=&page=` | Projection và lấy cả entity; `AsNoTracking`; chi phí `COUNT(*)`; `LIKE 'x%'` và `'%x%'`. Vì sao `customers_index` 13 cột vô dụng; thiết kế index đúng. |
| 2 | Chi tiết khách hàng kèm booking & đơn hàng | `GET /api/customers/{id}` | N+1 (cố tình viết sai rồi sửa); `Include` và `AsSplitQuery`; Dapper multi-mapping / `QueryMultiple`; LEFT JOIN do dữ liệu mồ côi; **polymorphic association**: lấy tour từ `tours` hay `tour_samples` theo `booking_type`, và cái bẫy "khớp nhầm id" khi quên điều kiện loại. |
| 3 | Tìm tour theo khoảng ngày / trạng thái / loại | `GET /api/tours`, `GET /api/tour-samples` | Sargability (hàm bọc cột ngày, `CONVERT`); parameter sniffing; đọc execution plan; covering index; `INCLUDE` thay vì đưa thêm cột khóa. |
| 4 | Xem log hoạt động 109 nghìn dòng (543 MB) | `GET /api/activity-logs?subjectType=&subjectId=` | Offset và keyset paging (trang thứ 1.000); tránh lấy `nvarchar(max)` khi liệt kê; index `(subject_type, subject_id, created_at)`. |
| 5 | Thông báo của người dùng | `GET /api/users/{userId}/notifications`, `PATCH /api/users/{userId}/notifications` | Ví dụ một index **tốt** sẵn có; cập nhật hàng loạt: vòng lặp `SaveChanges`, `ExecuteUpdate`, Dapper; trigger và `HasTrigger`. |
| 6 | Báo cáo doanh thu theo tháng / theo sale | `GET /api/reports/revenue?year=` | `GroupBy` trong LINQ được dịch thế nào; khi nào chuyển sang SQL thô (`FromSql` / Dapper); gọi một stored procedure sẵn có bằng cả hai cách. |
| 7 | Tour mà user X đang theo dõi (chỉ bảng `tours`; `tour_samples` cũng có `IdsNguoiTheoDoi` nhưng nằm ngoài phạm vi bài) | `GET /api/users/{id}/followed-tours` | Anti-pattern chuỗi ID phân tách bằng dấu phẩy: `LIKE`, `STRING_SPLIT`, và lý do nên chuẩn hóa. |
| 8 | Tạo booking (ghi) | `POST /api/bookings` | Transaction giữa `tour_customers` và `Orders` trong EF và Dapper; trigger; `HasTrigger`; khi nào phù hợp dùng EF tracking. |
| 9 | (Tùy chọn) EF nâng cao | — | Compiled queries, `DbContext` pooling, so sánh lại benchmark. |

### 5.4 Đo lường
- **Trong SQL:** `SET STATISTICS IO, TIME ON` và execution plan thực tế. Ghi `logical reads` và CPU time vào `notes.md`.
- **Trong .NET:** BenchmarkDotNet với `[MemoryDiagnoser]`. So EF và Dapper, so trước/sau index. Kết quả copy vào `notes.md`.
- **Khi chạy API:** header `X-Elapsed-Ms` và log SQL ra console.

### 5.5 Kiểm thử
- Test tích hợp xUnit chạy trên DemoStaging222 thật.
- Mỗi bài có ít nhất một test gọi cả hai cài đặt với cùng tham số và khẳng định kết quả bằng nhau (`BeEquivalentTo`).
- Test cho thao tác ghi chạy trong transaction rồi rollback.

### 5.6 Các quyết định bổ sung sau review _(đều là quyết định của Claude)_

**a. Nhiều phương án trong một bài.** Không chỉ có EF và Dapper: mỗi bài có thể có các bản "viết sai" hoặc "viết khác" để so sánh.
- Mỗi phương án là một class repository riêng (trong `Repositories/EfCore/` hoặc `Repositories/Dapper/`), đăng ký thành keyed implementation của interface repository của bài đó, với key theo dạng `<engine>-<variant>`. Ví dụ:
  - `ef-naive` (N+1), `ef-include`, `ef-split`, `dapper`
  - `ef-offset`, `ef-keyset`, `dapper-offset`, `dapper-keyset`
  - `ef-loop`, `ef-executeupdate`, `dapper`
- Endpoint chọn phương án bằng `?impl=<key>`. Mặc định là bản EF "đúng" của bài.
- Mỗi bài liệt kê các key của nó trong `notes.md` và trong mô tả OpenAPI.
- Test so khớp chạy **mọi** key của bài, so từng key với một bản chuẩn.
- Riêng hai phương án keyset và offset trả về dạng kết quả khác nhau, nên test chỉ so trang đầu tiên.
- Benchmark gọi trực tiếp các class này.

**b. Index tích lũy dần qua các bài.** Giống thực tế: index của bài trước vẫn giữ lại.
- "Trước" của mỗi bài nghĩa là trạng thái DB **sau khi đã áp dụng xong các bài trước**. `notes.md` ghi rõ các index đang có tại lúc đo.
- Index xấu bị xóa ở một bài (ví dụ `customers_index`) thì cũng bị xóa luôn cho các bài sau.
- Để tái lập kết quả, có `sql/00-baseline/restore.sql` để khôi phục từ file `.bak`. Sau đó chạy lần lượt các `index-up.sql` theo số thứ tự bài.
- Test và benchmark không phụ thuộc vào index, chỉ phụ thuộc dữ liệu.

**c. Tìm kiếm ở bài 1.**
- `search` khớp: `phone_number` theo tiền tố (`LIKE 'x%'`), `customer_code` khớp chính xác, `full_name` chứa chuỗi (`LIKE '%x%'`).
- Bài học chỉ ra phần nào dùng được index và phần nào không.
- Collation của DB là `SQL_Latin1_General_CP1_CI_AS`, tức phân biệt dấu: "Nguyen" không khớp "Nguyễn".
  - Phiên bản chính **không** xử lý bỏ dấu.
  - `notes.md` có thêm một phần phụ minh họa: `COLLATE Vietnamese_CI_AI` làm mất khả năng dùng index, và lựa chọn thay thế là computed column không dấu + index.

**d. Booking ở bài 8.**
- Chỉ ghi `tour_customers` (một dòng, `is_main_contact = 1`) và `Orders` (một dòng) trong cùng một transaction.
- Kiểm tra: tour tồn tại, customer tồn tại. Không kiểm tra sức chứa.
- Giá do client gửi lên (`price_per_slot`, `quantity`). `Orders.Total_Thu_Money = price_per_slot * quantity`.
- Request có `tourKind` (`group` | `fit`) để biết tìm tour ở `tours` hay `tour_samples`.
  - `booking_type` (ở `tour_customers`) và `Booking_type` (ở `Orders`) lấy bằng `tour_type` của tour tìm được: luôn là 2 với tour FIT.
- Trigger đã biết:
  - `trg_InsertNotificationAfterInsertTourCustomers` sinh thông báo khi thêm `tour_customers`.
  - `trg_tour_customers_Change` và `trg_Orders_Change` ghi audit.
- Bước đầu của bài 8 là đọc đầy đủ định nghĩa các trigger này, để biết cột nào phải có giá trị (ví dụ `INS_UID`), rồi ghi các cột đó vào `notes.md`.
- Test ghi luôn rollback.

**e. Doanh thu ở bài 6.**
- Định nghĩa doanh thu lấy theo stored procedure có sẵn `usp_ThongKeDoanhThu_v2`, vì đây là định nghĩa "thật" của hệ thống.
- Bước đầu của bài 6 là đọc SP này và ghi lại định nghĩa: bảng nguồn, cột ngày quyết định tháng, cách gán cho sale.
- Bản LINQ và bản Dapper phải tái hiện **đúng** định nghĩa đó, và test so khớp với kết quả SP.
- Nếu SP quá phức tạp để tái hiện trong một bài, thu hẹp lại: bản SP chỉ được gọi để so sánh, còn LINQ/Dapper dùng định nghĩa đơn giản `SUM(Orders.Total_Thu_Money)` theo tháng của `Orders.INS_DTTM`, nhóm sale theo `Orders.INS_UID` (người tạo đơn). Không dùng `tour_sellers`, vì bảng đó chỉ gắn với tour FIT. Ghi rõ sự khác biệt này trong `notes.md`.

## 6. Để lại cho builder
- Tên chính xác của class, DTO, các trường trong DTO.
- Chọn stored procedure cụ thể cho bài 6.
- Tham số benchmark: các giá trị `id`, khoảng ngày, kích thước trang.
- Thư viện assertion: FluentAssertions hoặc Shouldly.
- Có `git init` hay không. Thư mục hiện chưa phải repo.
