USE SlandDesktop;
GO

UPDATE orders
SET status = N'Đã hủy'
WHERE status = N'Da huy';
GO

UPDATE orders
SET status = N'Chờ xử lý'
WHERE status = N'Cho xu ly';
GO

UPDATE orders
SET payment_status = N'Chưa thanh toán'
WHERE payment_status IS NULL OR payment_status = N'Chua thanh toan';
GO
