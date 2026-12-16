using System;
using System.Configuration;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;

namespace MilkTeaShop
{
    // Tự tạo database + bảng + dữ liệu mẫu nếu máy chưa có (an toàn khi chạy nhiều lần).
    // File Database/setup_2500021410.sql vẫn được giữ trong bài nộp.
    public static class DbSetup
    {
        private static readonly string[] Statements = new[]
        {
            @"IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
              CREATE TABLE dbo.Users (
                  UserId INT IDENTITY(1,1) PRIMARY KEY,
                  Username NVARCHAR(50) NOT NULL UNIQUE,
                  [Password] NVARCHAR(100) NOT NULL,
                  FullName NVARCHAR(100) NOT NULL)",

            @"IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
              CREATE TABLE dbo.Products (
                  ProductId INT IDENTITY(1,1) PRIMARY KEY,
                  [Name] NVARCHAR(100) NOT NULL,
                  Price DECIMAL(18,0) NOT NULL CHECK (Price >= 0),
                  [Description] NVARCHAR(500) NULL)",

            @"IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
              CREATE TABLE dbo.Orders (
                  OrderId INT IDENTITY(1,1) PRIMARY KEY,
                  UserId INT NOT NULL,
                  OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
                  TotalAmount DECIMAL(18,0) NOT NULL,
                  CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId))",

            @"IF OBJECT_ID(N'dbo.OrderDetails', N'U') IS NULL
              CREATE TABLE dbo.OrderDetails (
                  OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
                  OrderId INT NOT NULL,
                  ProductId INT NOT NULL,
                  Price DECIMAL(18,0) NOT NULL,
                  Quantity INT NOT NULL DEFAULT 1 CHECK (Quantity > 0),
                  CONSTRAINT FK_OD_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId),
                  CONSTRAINT FK_OD_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId))",

            @"IF NOT EXISTS (SELECT 1 FROM dbo.Users)
              INSERT INTO dbo.Users (Username, [Password], FullName) VALUES
                  (N'admin', N'123456', N'Quản trị viên'),
                  (N'user1', N'123456', N'Nguyễn Văn A')",

            @"IF NOT EXISTS (SELECT 1 FROM dbo.Products)
              INSERT INTO dbo.Products ([Name], Price, [Description]) VALUES
                  (N'Trà sữa trân châu đen', 35000, N'Trà đen pha sữa béo, topping trân châu đen dai mềm nấu mỗi ngày.'),
                  (N'Trà sữa matcha', 40000, N'Bột matcha Nhật Bản kết hợp sữa tươi, vị thanh nhẹ và hơi đắng nhẹ.'),
                  (N'Trà sữa khoai môn', 38000, N'Khoai môn nghiền mịn, vị béo ngậy, màu tím tự nhiên.'),
                  (N'Trà sữa socola', 38000, N'Socola đậm vị pha cùng sữa, phù hợp người thích ngọt.'),
                  (N'Trà đào cam sả', 32000, N'Trà trái cây với đào miếng, cam tươi và sả thơm, không có sữa.'),
                  (N'Hồng trà sữa', 30000, N'Hồng trà truyền thống pha sữa, vị cân bằng, dễ uống.')"
        };

        public static void EnsureCreated()
        {
            try
            {
                var cs = ConfigurationManager.ConnectionStrings["MilkTeaContext"];
                if (cs == null) return;

                string providerCs = new EntityConnectionStringBuilder(cs.ConnectionString).ProviderConnectionString;
                string dbName = new SqlConnectionStringBuilder(providerCs).InitialCatalog;
                if (string.IsNullOrEmpty(dbName)) return;

                // 1. Chưa có database thì tạo (kết nối vào master)
                var master = new SqlConnectionStringBuilder(providerCs) { InitialCatalog = "master" };
                using (var conn = new SqlConnection(master.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT DB_ID(@n)", conn))
                    {
                        cmd.Parameters.AddWithValue("@n", dbName);
                        object id = cmd.ExecuteScalar();
                        if (id == null || id == DBNull.Value)
                        {
                            using (var create = new SqlCommand("CREATE DATABASE [" + dbName.Replace("]", "]]") + "]", conn))
                                create.ExecuteNonQuery();
                        }
                    }
                }

                // 2. Chưa có bảng / dữ liệu thì tạo
                using (var conn = new SqlConnection(providerCs))
                {
                    conn.Open();
                    foreach (string sql in Statements)
                    {
                        using (var cmd = new SqlCommand(sql, conn))
                            cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Không đủ quyền hoặc SQL Server tắt: bỏ qua, trang đăng nhập sẽ báo lỗi dễ hiểu
                System.Diagnostics.Debug.WriteLine("DbSetup: " + ex.Message);
            }
        }
    }
}