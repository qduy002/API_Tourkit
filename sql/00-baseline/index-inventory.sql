-- Liệt kê toàn bộ index của các bảng lõi: cột khóa, cột INCLUDE, và số lần được dùng.
-- Lưu ý: sys.dm_db_index_usage_stats bị reset mỗi khi SQL Server khởi động lại.
USE DemoStaging222;

SELECT
    t.name                                             AS [table],
    i.name                                             AS [index],
    i.type_desc                                        AS [type],
    i.is_primary_key                                   AS [pk],
    i.is_unique                                        AS [unique],
    STUFF((SELECT ', ' + c.name + CASE WHEN ic.is_descending_key = 1 THEN ' DESC' ELSE '' END
           FROM sys.index_columns ic
           JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
           WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.is_included_column = 0
           ORDER BY ic.key_ordinal
           FOR XML PATH('')), 1, 2, '')               AS [key_columns],
    STUFF((SELECT ', ' + c.name
           FROM sys.index_columns ic
           JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
           WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.is_included_column = 1
           FOR XML PATH('')), 1, 2, '')               AS [included_columns],
    ISNULL(us.user_seeks, 0)                           AS [seeks],
    ISNULL(us.user_scans, 0)                           AS [scans],
    ISNULL(us.user_lookups, 0)                         AS [lookups],
    ISNULL(us.user_updates, 0)                         AS [updates]
FROM sys.indexes i
JOIN sys.tables t ON t.object_id = i.object_id
LEFT JOIN sys.dm_db_index_usage_stats us
       ON us.database_id = DB_ID() AND us.object_id = i.object_id AND us.index_id = i.index_id
WHERE i.type > 0
  AND t.name IN ('tours', 'tour_customers', 'tour_sellers', 'customers', 'customer_type', 'customer_source',
                 'Orders', 'Order_Chi', 'providers', 'users', 'ActivityLogsNewVersion',
                 'NotificationOfEachUser', 'N_ReceiptVoucher', 'N_PaymentVoucher')
ORDER BY t.name, i.index_id;
