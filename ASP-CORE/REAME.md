
**Website cửa hàng phim trực tuyến – ASP.NET Core MVC**


## 1. Thông tin bài tập

- **Sinh viên:** Nguyễn Mười Nhiên (Nguyen Muoi Nhien)
- **MSSV:** 31241026871
- **Môn học:** Phát triển ứng dụng thương mại điện tử
- **Dự án:** Website bán phim Meowy Christmas Movie Store
- **Hình thức:** Bài tập cá nhân

## 2. Giới thiệu dự án

**Meowy Christmas Movie Store** là website cửa hàng phim trực tuyến, xây dựng trên nền tảng **ASP.NET Core MVC**. Website cho phép người dùng xem thông tin phim theo thể loại, thêm phim vào giỏ hàng và điền thông tin giao hàng khi đặt mua.

Giao diện được thiết kế theo phong cách **mèo con Kawaii kết hợp Giáng sinh**, sử dụng tông màu hồng pastel, kem sữa, các thẻ sản phẩm bo góc và hình minh họa mèo con.

## 3. Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ | C# |
| Framework | ASP.NET Core MVC (.NET 10) |
| Truy cập dữ liệu | Entity Framework Core 10 |
| Cơ sở dữ liệu | Microsoft SQL Server |
| Xác thực người dùng | ASP.NET Core Identity |
| Front-end | Razor Views, HTML, CSS, JavaScript, Bootstrap |
| Quản lý mã nguồn | Git, GitHub |
| Hosting thử nghiệm | Somee |

## 4. Chức năng chính

### Quản lý phim và thể loại
- Hiển thị danh sách phim, poster, giá, mô tả, ngày phát hành, đánh giá và thể loại.
- Xem chi tiết, thêm, chỉnh sửa và xóa phim.
- Tải ảnh poster khi thêm hoặc cập nhật phim.
- Quản lý danh mục thể loại phim.
- Dữ liệu minh họa: **6 phim, 4 thể loại** (Viễn tưởng, Hành động, Kinh dị, Lãng mạn).

### Tài khoản người dùng
- Đăng ký và đăng nhập bằng ASP.NET Core Identity.
- Các chức năng quản lý tài khoản theo cấu hình Identity của ứng dụng.

### Giỏ hàng và đặt hàng
- Thêm phim vào giỏ hàng.
- Hiển thị số lượng, đơn giá và tổng tiền.
- Xóa phim khỏi giỏ hàng, tiếp tục mua sắm.
- Nhập họ tên, email, địa chỉ và số điện thoại khi Checkout.
- Lưu thông tin hóa đơn, chi tiết hóa đơn và giao hàng vào SQL Server.
- Có chức năng gửi thông báo email qua SMTP khi được cấu hình hợp lệ.

### Giao diện
- Chủ đề **Meowy Christmas** với hình mèo con và màu sắc Giáng sinh.
- Bố cục sản phẩm theo dạng thẻ, thiết kế responsive cơ bản.
- Giao diện thống nhất giữa trang danh sách phim, giỏ hàng, Checkout và trang thông báo đặt hàng.

## 5. Cấu trúc mã nguồn

```text
ASP-CORE/
├── README.md
└── SourceCode/
    ├── Areas/                 # Các trang Identity (nếu có)
    ├── Controllers/           # Điều khiển yêu cầu HTTP
    ├── Data/                  # ApplicationDbContext
    ├── Extension/             # Tiện ích Session, gửi email
    ├── Migrations/            # Migration của Entity Framework Core
    ├── Models/                # Movie, Genre, HoaDon, ChiTietHoaDon...
    ├── Properties/            # Cấu hình chạy ứng dụng
    ├── Validation/            # Các thuộc tính kiểm tra dữ liệu
    ├── Views/                 # Razor Views
    ├── wwwroot/               # CSS, JS, poster phim, ảnh mèo
    ├── Program.cs             # Khởi tạo và cấu hình ứng dụng
    ├── appsettings.example.json  # Cấu hình mẫu, nếu được cung cấp
    └── 31241026871_NguyenMuoiNhien.csproj
```

> Cấu trúc có thể thay đổi tùy các file thực tế trong repository. Các thư mục `bin/`, `obj/`, `publish/` và file chứa thông tin bí mật không được đưa lên GitHub.

## 6. Hướng dẫn chạy trên máy tính

### Yêu cầu
- .NET SDK 10.
- SQL Server (có thể dùng SQL Server được cấp trên Somee).
- Visual Studio Code hoặc Visual Studio.
- Công cụ `dotnet-ef` phù hợp nếu cần áp dụng migrations.

### Các bước

**Bước 1:** Clone repository và mở thư mục `ASP-CORE/SourceCode` (thư mục có file `.csproj`).

**Bước 2:** Tạo file `appsettings.json` từ cấu hình mẫu hoặc theo cấu trúc ứng dụng. Cấu hình chuỗi kết nối `ConnectionStrings:DefaultConnection` đến SQL Server của bạn. Không sử dụng mật khẩu có trong ví dụ công khai.

Ví dụ cấu hình **chỉ chứa placeholder**:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DATABASE;User Id=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=True"
  },
  "Email": {
    "Address": "your-email@example.com",
    "AppPassword": "YOUR_GMAIL_APP_PASSWORD"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**Bước 3:** Mở Terminal tại thư mục có `.csproj`, sau đó chạy:

```powershell
dotnet restore
dotnet build
```

**Bước 4:** Nếu cần khởi tạo/cập nhật database và đã cấu hình đúng chuỗi kết nối:

```powershell
dotnet ef database update
```

**Bước 5:** Chạy ứng dụng:

```powershell
dotnet run --launch-profile https
```

Truy cập địa chỉ HTTPS mà Terminal hiển thị (trong quá trình phát triển thường là `https://localhost:7117`).

> **Lưu ý:** Nếu dùng database Somee đã có dữ liệu, không cần tạo lại hoặc nạp lại toàn bộ dữ liệu. Chỉ thực hiện migrations sau khi đã kiểm tra database đích.

## 7. Triển khai website

Dự án có thể được xuất bản bằng lệnh:

```powershell
dotnet publish -c Release --self-contained false -o ./publish
```

Quá trình thử nghiệm triển khai trên **Somee** từng gặp giới hạn dung lượng lưu trữ, thiếu thư viện khi upload không đầy đủ và lỗi xử lý yêu cầu ở môi trường Production. Kết quả triển khai cuối cùng cần được kiểm tra trực tiếp; việc build thành công trên máy không đồng nghĩa website trên hosting đã hoạt động hoàn chỉnh.

## 8. Lưu ý bảo mật

- Không commit mật khẩu SQL Server, Gmail App Password, `.env` hoặc các file cấu hình chứa bí mật lên GitHub.
- Nên dùng cấu hình môi trường hoặc **.NET User Secrets** cho dữ liệu bí mật ở máy phát triển.
- Không đưa thư mục `bin/`, `obj/`, `publish/`, logs hoặc file backup vào repository.
- Nếu thông tin đăng nhập từng được đẩy lên repository công khai, cần thay thông tin đó; xóa file khỏi commit mới không xóa lịch sử đã công bố.

## 9. Thông tin dự án

**Tác giả:** Nguyễn Muội Nhiên – **31241026871**  

