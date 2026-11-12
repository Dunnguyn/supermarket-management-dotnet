USE [SupermarketManagement];
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Role WHERE code='ADMIN') INSERT dbo.Role(code,name,description) VALUES ('ADMIN',N'Quản trị viên',N'Toàn quyền quản trị hệ thống');
IF NOT EXISTS (SELECT 1 FROM dbo.Role WHERE code='MANAGER') INSERT dbo.Role(code,name,description) VALUES ('MANAGER',N'Quản lý',N'Quản lý hàng hóa, nhà cung cấp và báo cáo');
IF NOT EXISTS (SELECT 1 FROM dbo.Role WHERE code='CASHIER') INSERT dbo.Role(code,name,description) VALUES ('CASHIER',N'Thu ngân',N'Tạo giao dịch bán hàng');
IF NOT EXISTS (SELECT 1 FROM dbo.Role WHERE code='STOCKKEEPER') INSERT dbo.Role(code,name,description) VALUES ('STOCKKEEPER',N'Thủ kho',N'Quản lý nhập kho và điều chỉnh tồn');
IF NOT EXISTS (SELECT 1 FROM dbo.Unit WHERE code='PCS') INSERT dbo.Unit(code,name,symbol) VALUES ('PCS',N'Cái',N'cái');
IF NOT EXISTS (SELECT 1 FROM dbo.Unit WHERE code='KG') INSERT dbo.Unit(code,name,symbol) VALUES ('KG',N'Kilogram',N'kg');
IF NOT EXISTS (SELECT 1 FROM dbo.Unit WHERE code='L') INSERT dbo.Unit(code,name,symbol) VALUES ('L',N'Lít',N'l');
IF NOT EXISTS (SELECT 1 FROM dbo.Unit WHERE code='BOX') INSERT dbo.Unit(code,name,symbol) VALUES ('BOX',N'Hộp',N'hộp');
IF NOT EXISTS (SELECT 1 FROM dbo.Category WHERE code='GENERAL') INSERT dbo.Category(code,name,created_at,updated_at) VALUES ('GENERAL',N'Hàng hóa chung',SYSUTCDATETIME(),SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.Brand WHERE name=N'Chưa phân loại') INSERT dbo.Brand(name,description) VALUES (N'Chưa phân loại',N'Nhà sản xuất chưa cập nhật');
IF NOT EXISTS (SELECT 1 FROM dbo.StoreSetting WHERE store_setting_id=1) INSERT dbo.StoreSetting(store_setting_id,store_name,currency_code,timezone,default_tax_rate,updated_at) VALUES (1,N'Supermarket','VND','Asia/Ho_Chi_Minh',0,SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.InvoiceSetting WHERE invoice_setting_id=1) INSERT dbo.InvoiceSetting(invoice_setting_id,invoice_prefix,next_sequence,number_padding,paper_size,updated_at) VALUES (1,'INV',1,6,'80MM',SYSUTCDATETIME());
GO