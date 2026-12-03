-- =====================================================
-- File setup toan bo DB cho ung dung web ban tra sua
-- DB name: 2500021410 (theo yeu cau de bai)
-- Chay tren SQL Server localhost bang SSMS (Ctrl + A roi F5)
-- =====================================================

USE master;
GO

IF DB_ID(N'2500021410') IS NOT NULL
BEGIN
    ALTER DATABASE [2500021410] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [2500021410];
END
GO

CREATE DATABASE [2500021410];
GO

USE [2500021410];
GO

-- ---------- Bang ----------
CREATE TABLE Users (
    UserId    INT IDENTITY(1,1) PRIMARY KEY,
    Username  NVARCHAR(50)  NOT NULL UNIQUE,
    [Password] NVARCHAR(100) NOT NULL,
    FullName  NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Products (
    ProductId   INT IDENTITY(1,1) PRIMARY KEY,
    [Name]      NVARCHAR(100) NOT NULL,
    Price       DECIMAL(18,0) NOT NULL CHECK (Price >= 0),
    [Description] NVARCHAR(500) NULL
);
GO

CREATE TABLE Orders (
    OrderId     INT IDENTITY(1,1) PRIMARY KEY,
    UserId      INT NOT NULL,
    OrderDate   DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(18,0) NOT NULL,
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

CREATE TABLE OrderDetails (
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId       INT NOT NULL,
    ProductId     INT NOT NULL,
    Price         DECIMAL(18,0) NOT NULL,   -- gia tai thoi diem thanh toan
    Quantity      INT NOT NULL DEFAULT 1 CHECK (Quantity > 0),
    CONSTRAINT FK_OD_Orders   FOREIGN KEY (OrderId)   REFERENCES Orders(OrderId),
    CONSTRAINT FK_OD_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
GO

-- ---------- Du lieu mau ----------
INSERT INTO Users (Username, [Password], FullName) VALUES
(N'admin', N'123456', N'Quản trị viên'),
(N'user1', N'123456', N'Nguyễn Văn A');
GO

INSERT INTO Products ([Name], Price, [Description]) VALUES
(N'Trà sữa trân châu đen', 35000, N'Trà đen pha sữa béo, topping trân châu đen dai mềm nấu mỗi ngày.'),
(N'Trà sữa matcha',        40000, N'Bột matcha Nhật Bản kết hợp sữa tươi, vị thanh nhẹ và hơi đắng nhẹ.'),
(N'Trà sữa khoai môn',     38000, N'Khoai môn nghiền mịn, vị béo ngậy, màu tím tự nhiên.'),
(N'Trà sữa socola',        38000, N'Socola đậm vị pha cùng sữa, phù hợp người thích ngọt.'),
(N'Trà đào cam sả',        32000, N'Trà trái cây với đào miếng, cam tươi và sả thơm, không có sữa.'),
(N'Hồng trà sữa',          30000, N'Hồng trà truyền thống pha sữa, vị cân bằng, dễ uống.');
GO

-- Kiem tra nhanh
SELECT * FROM Users;
SELECT * FROM Products;
GO
