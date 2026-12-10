-- Bài 0: Backup trạng thái gốc của DemoStaging222
-- Chạy MỘT LẦN trước bài 1. File .bak dùng để khôi phục về trạng thái ban đầu (xem restore.sql).
-- Ghi vào thư mục backup mặc định của instance để tránh lỗi quyền ghi (service account của SQL Server
-- thường không có quyền ghi vào thư mục tùy ý như D:\Backup).
DECLARE @dir  nvarchar(512) = CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(512));
DECLARE @file nvarchar(600) = @dir + N'\DemoStaging222_baseline.bak';

PRINT N'Backup tới: ' + @file;

BACKUP DATABASE DemoStaging222
TO DISK = @file
WITH INIT, COPY_ONLY, COMPRESSION, STATS = 10;
