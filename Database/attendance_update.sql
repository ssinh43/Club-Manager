-- Cap nhat CSDL cho chuc nang dang ky va diem danh su kien
-- Chay nhieu lan khong bi loi.

-- ===== PHAN 1: them 3 cot cho EventRegistrations =====
IF COL_LENGTH('EventRegistrations','Status') IS NULL
    ALTER TABLE EventRegistrations ADD Status nvarchar(max) NULL;
IF COL_LENGTH('EventRegistrations','IsAttended') IS NULL
    ALTER TABLE EventRegistrations ADD IsAttended bit NOT NULL DEFAULT 0;
IF COL_LENGTH('EventRegistrations','AttendedDate') IS NULL
    ALTER TABLE EventRegistrations ADD AttendedDate datetime2 NULL;
GO
EXEC('UPDATE EventRegistrations SET Status = N''Đã đăng ký'' WHERE Status IS NULL');
GO

-- ===== PHAN 2: menu admin cho Quan ly dang ky va Quan ly diem danh =====
DECLARE @p int, @o int;

IF NOT EXISTS (SELECT 1 FROM AdminMenu WHERE ControllerName = N'Registration')
BEGIN
    SELECT @o = ISNULL(MAX(ItemOrder), 0) + 1 FROM AdminMenu WHERE ItemLevel = 1;
    INSERT AdminMenu (ItemName, ItemLevel, ParentLevel, ItemOrder, ControllerName, ActionName, AreaName, ItemTarget, IdName, Icon, IsActive)
    VALUES (N'Quản lý đăng ký', 1, 0, @o, N'Registration', N'Index', N'Admin', N'nav-reg', N'nav-reg', N'bi bi-journal-check', 1);
    SET @p = SCOPE_IDENTITY();
    INSERT AdminMenu (ItemName, ItemLevel, ParentLevel, ItemOrder, ControllerName, ActionName, AreaName, ItemTarget, IdName, Icon, IsActive)
    VALUES (N'Danh sách đăng ký', 2, @p, 1, N'Registration', N'Index', N'Admin', NULL, NULL, N'bi bi-circle', 1),
           (N'Thêm đăng ký',      2, @p, 2, N'Registration', N'Create', N'Admin', NULL, NULL, N'bi bi-circle', 1);
END

IF NOT EXISTS (SELECT 1 FROM AdminMenu WHERE ControllerName = N'Attendance')
BEGIN
    SELECT @o = ISNULL(MAX(ItemOrder), 0) + 1 FROM AdminMenu WHERE ItemLevel = 1;
    INSERT AdminMenu (ItemName, ItemLevel, ParentLevel, ItemOrder, ControllerName, ActionName, AreaName, ItemTarget, IdName, Icon, IsActive)
    VALUES (N'Quản lý điểm danh', 1, 0, @o, N'Attendance', N'Index', N'Admin', N'nav-att', N'nav-att', N'bi bi-qr-code-scan', 1);
    SET @p = SCOPE_IDENTITY();
    INSERT AdminMenu (ItemName, ItemLevel, ParentLevel, ItemOrder, ControllerName, ActionName, AreaName, ItemTarget, IdName, Icon, IsActive)
    VALUES (N'Điểm danh', 2, @p, 1, N'Attendance', N'Index', N'Admin', NULL, NULL, N'bi bi-circle', 1);
END
GO

-- ===== PHAN 3: menu nguoi dung "Diem danh" tro dung trang diem danh cua nguoi dung =====
UPDATE tblMenu SET ControllerName = N'Registration', ActionName = N'Attendance'
WHERE ControllerName = N'Attendance' AND ActionName = N'History';
GO
