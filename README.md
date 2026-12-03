# MilkTeaShop

Ứng dụng web bán trà sữa — bài tiểu luận cuối kỳ môn Lập trình Web.

## Công nghệ

- ASP.NET Web Application (.NET Framework 4.8), mô hình MVC
- Entity Framework 6 (Database First), ADO.NET, LINQ
- SQL Server (localhost)

## Chức năng

1. Đăng nhập (Session)
2. Danh sách sản phẩm (tên, giá, nút xem giỏ hàng)
3. Chi tiết sản phẩm (tên, giá, mô tả, nút cho vào giỏ hàng, nút xem giỏ hàng)
4. Giỏ hàng (danh sách, giá từng sản phẩm, gỡ bỏ từng sản phẩm, tổng tiền, nút thanh toán)
5. Hóa đơn sau khi thanh toán (danh sách sản phẩm, giá từng sản phẩm, tổng tiền)

## Cách chạy

1. Mở SQL Server Management Studio, kết nối `localhost`.
2. Mở file `Database/setup_2500021410.sql` và chạy toàn bộ (F5). Script tạo database `2500021410`, các bảng và dữ liệu mẫu.
3. Mở `MilkTeaShop.slnx` bằng Visual Studio 2022 (bản 17.10 trở lên) hoặc Visual Studio 2026.
4. Nếu Visual Studio báo thiếu thư viện, chuột phải solution chọn **Restore NuGet Packages**.
5. Kiểm tra connection string trong `MilkTeaShop/Web.config` (mặc định: `data source=localhost; initial catalog=2500021410; integrated security=True`). Nếu SQL Server dùng tên instance khác (ví dụ `.\SQLEXPRESS`) thì sửa `data source` cho phù hợp.
6. Nhấn **F5** để chạy.

## Tài khoản thử nghiệm

| Tên đăng nhập | Mật khẩu |
|---|---|
| admin | 123456 |
| user1 | 123456 |

## Cấu trúc CSDL

- `Users` (UserId, Username, Password, FullName)
- `Products` (ProductId, Name, Price, Description)
- `Orders` (OrderId, UserId, OrderDate, TotalAmount)
- `OrderDetails` (OrderDetailId, OrderId, ProductId, Price, Quantity)
