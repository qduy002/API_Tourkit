# Bài 0 — Trạng thái gốc (baseline)

## Backup

| Thời điểm | Kích thước (nén) | File |
|---|---|---|
| 2026-12-10 21:50:27 | 157.1 MB | `C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\Backup\DemoStaging222_baseline.bak` |

DB có 107.409 page (~840 MB), backup mất 0,8 giây.

Khôi phục bằng `restore.sql`. Sau khi khôi phục, chạy lần lượt `index-up.sql` của bài 01 → N để tái lập trạng thái của bài N.

## Index của các bảng lõi tại baseline

Cột **seek/scan/lookup/update** lấy từ `sys.dm_db_index_usage_stats`. Bộ đếm này bị reset mỗi lần SQL Server khởi động lại, nên ở đây gần như bằng 0: DB này không có ứng dụng nào đang chạy. Con số chỉ có ý nghĩa sau khi API chạy một thời gian.

| Bảng | Index | Loại | Cột khóa | INCLUDE | seek/scan/lookup/update |
|---|---|---|---|---|---|
| ActivityLogsNewVersion | PK__Activity__3213E83F61E9C733 | PK CLUSTERED | id |  | 0/4/0/0 |
| customer_source | PK__customer__3213E83F471146CA | PK CLUSTERED | id |  | 0/0/0/0 |
| customer_type | PK_customer_type | PK CLUSTERED | id |  | 0/0/0/0 |
| customers | PK__customer__3213E83FAD4A5978 | PK CLUSTERED | id |  | 2/1/0/0 |
| customers | customers_index | NONCLUSTERED | phone_number, id_type, id_status, INS_DTTM, INS_UID, status, birthday, customer_type_id, customer_source_id, customer_code, marketId, city, LeadCustomerId, trash_status | full_name, gen_der, address, dataServices, IdsNguoiTheoDoi, tagCustomer | 1/0/0/0 |
| N_PaymentVoucher | PK__N_Paymen__3214EC07DA973270 | PK CLUSTERED | Id |  | 0/0/0/0 |
| N_PaymentVoucher | INX_NPaymentVoucher_OrderId | NONCLUSTERED | Order_Id, Voucher_Dttm, Status, INS_UID, INS_DTTM, LoaiPhieuThu, Order_Provider_Money_Id | Voucher_Code, Voucher_Title, Payment_Money, IdsNguoiTheoDoi | 0/0/0/0 |
| N_ReceiptVoucher | PK__N_Receip__3214EC075E6EAFF5 | PK CLUSTERED | Id |  | 0/0/0/0 |
| N_ReceiptVoucher | INX_NReceiptVoucher_OrderChiId | NONCLUSTERED | Order_Id, Voucher_Dttm, Order_Chi_Id, Status, INS_UID, INS_DTTM, LoaiPhieuChi, Order_Provider_Money_Id | Voucher_Code, Voucher_Title, Payment_Money, IdsNguoiTheoDoi | 0/0/0/0 |
| NotificationOfEachUser | PK__Notifica__3214EC07786EE07E | PK CLUSTERED | Id |  | 0/0/0/0 |
| NotificationOfEachUser | IX_NotificationOfEachUser_UserId_IsRead_Date | NONCLUSTERED | UserId, IsRead, INS_DTTM DESC |  | 0/1/0/0 |
| Order_Chi | PK__Order_Ch__3213E83F2E839DB7 | PK CLUSTERED | id |  | 0/0/0/0 |
| Order_Chi | Order_Chi_index | NONCLUSTERED | Order_Id, provider_id, service_id, TypeService | check_email, total_chi | 0/0/0/0 |
| Order_Chi | Order_Chi_ReportProvider_index | NONCLUSTERED | Order_Id, TypeService |  | 0/1/0/0 |
| Orders | PK__Orders__3214EC07A9784AB4 | PK CLUSTERED | Id |  | 0/0/0/0 |
| Orders | Orders_index | NONCLUSTERED | Tour_Id, Booking_type, Customer_Id, status, INS_UID, INS_DTTM, IsGhiNhanDongTien | Total_Thu_Money, Total_Chi_Money | 0/4/0/0 |
| providers | PK__provider__3213E83F18A836BF | PK CLUSTERED | id |  | 0/0/0/0 |
| tour_customers | PK__tour_cus__3213E83F1AB43E4E | PK CLUSTERED | id |  | 0/0/0/0 |
| tour_customers | IDX_TourSample_TourCustomer | NONCLUSTERED | tour_id, customer_id, booking_type, INS_UID, is_main_contact, status | price_per_slot, quantity, dataServices | 1/3/0/0 |
| tour_sellers | UK_TourSellers | NONCLUSTERED UNIQUE | tour_id, user_id |  | 0/0/0/0 |
| tour_sellers | tour_sellers_index | NONCLUSTERED | tour_id, user_id, INS_DTTM |  | 0/0/0/0 |
| tours | PK__tours__3213E83F43E67C57 | PK CLUSTERED | id |  | 0/1/0/0 |
| tours | toursearch | NONCLUSTERED | tour_code, booking_date, departure_date, end_date, tour_type, status, INS_DTTM, ma_yeu_cau, INS_UID, marketId | title, NgayDenHanTT, IdsNguoiTheoDoi, TermsNote, paid_date, so_luong, NguoiPhuTrach | 0/6/0/0 |
| users | PK__users__3213E83FE312F39E | PK CLUSTERED | id |  | 0/0/0/0 |
| users | users_index | NONCLUSTERED | id, full_name, user_name, ChiNhanh |  | 0/1/0/0 |
| users | IX_users_doopage_staff_id | NONCLUSTERED | doopage_staff_id |  | 0/0/0/0 |

## Câu lệnh tạo lại nguyên văn (dùng cho `index-down.sql`)

Chỉ gồm các index mà các bài học có thể xóa hoặc thay thế.

```sql
CREATE NONCLUSTERED INDEX [customers_index] ON dbo.[customers]
  ([phone_number], [id_type], [id_status], [INS_DTTM], [INS_UID], [status], [birthday], [customer_type_id],
   [customer_source_id], [customer_code], [marketId], [city], [LeadCustomerId], [trash_status])
  INCLUDE ([full_name], [gen_der], [address], [dataServices], [IdsNguoiTheoDoi], [tagCustomer]);

CREATE NONCLUSTERED INDEX [toursearch] ON dbo.[tours]
  ([tour_code], [booking_date], [departure_date], [end_date], [tour_type], [status], [INS_DTTM], [ma_yeu_cau], [INS_UID], [marketId])
  INCLUDE ([title], [NgayDenHanTT], [IdsNguoiTheoDoi], [TermsNote], [paid_date], [so_luong], [NguoiPhuTrach]);

CREATE NONCLUSTERED INDEX [Orders_index] ON dbo.[Orders]
  ([Tour_Id], [Booking_type], [Customer_Id], [status], [INS_UID], [INS_DTTM], [IsGhiNhanDongTien])
  INCLUDE ([Total_Thu_Money], [Total_Chi_Money]);

CREATE NONCLUSTERED INDEX [IDX_TourSample_TourCustomer] ON dbo.[tour_customers]
  ([tour_id], [customer_id], [booking_type], [INS_UID], [is_main_contact], [status])
  INCLUDE ([price_per_slot], [quantity], [dataServices]);
```

## Nhận xét ban đầu (dùng cho các bài sau)

- **Index "nhồi cột".** `customers_index` có 14 cột khóa, `toursearch` 10 cột, `Orders_index` 7 cột. SQL Server chỉ seek được theo **cột đầu tiên** (và các cột kế tiếp nếu điều kiện là so sánh bằng). Vì vậy:
  - lọc theo `customer_type_id` không dùng được `customers_index`;
  - lọc theo `departure_date` không dùng được `toursearch`.
- **Cột `nvarchar(max)` bị INCLUDE** (`dataServices`, `title`, `TermsNote`, …) làm index phình to, và mỗi lần ghi lại tốn thêm chi phí cập nhật.
- **Index trùng lặp.** Trên `tour_sellers`, `UK_TourSellers (tour_id, user_id)` và `tour_sellers_index (tour_id, user_id, INS_DTTM)` gần như trùng nhau.
- **Index đúng chuẩn.** `IX_NotificationOfEachUser_UserId_IsRead_Date` khớp chính xác kiểu truy vấn "thông báo chưa đọc của user, mới nhất trước" (bài 5).
- **Bảng lớn nhất chỉ có PK.** `ActivityLogsNewVersion` (327 nghìn dòng, 543 MB) không có index phụ nào (bài 4).
