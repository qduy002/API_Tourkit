-- Khôi phục DemoStaging222 về trạng thái gốc (file tạo bởi backup.sql).
-- CẢNH BÁO: ghi đè toàn bộ DB hiện tại — mọi index/dữ liệu thêm sau backup sẽ mất.
-- Sau khi restore, muốn tái lập bài N thì chạy lần lượt index-up.sql của bài 01..N.
USE master;
DECLARE @file nvarchar(600) = CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(512))
                            + N'\DemoStaging222_baseline.bak';

ALTER DATABASE DemoStaging222 SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

RESTORE DATABASE DemoStaging222
FROM DISK = @file
WITH REPLACE, STATS = 10;

ALTER DATABASE DemoStaging222 SET MULTI_USER;
