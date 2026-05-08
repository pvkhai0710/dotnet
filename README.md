# Hotel Management API - .NET 6 với Entity Framework Core

Một API RESTful hoàn chỉnh để quản lý khách sạn, phòng, khách, và đặt phòng.

## Tính năng

- ✅ Quản lý Khách sạn (Hotels)
- ✅ Quản lý Loại phòng (Room Types)
- ✅ Quản lý Phòng (Rooms)
- ✅ Quản lý Khách (Guests)
- ✅ Quản lý Đặt phòng (Bookings)
- ✅ Tính năng kiểm tra phòng trống
- ✅ Swagger API Documentation

## Công nghệ sử dụng

- .NET 6
- Entity Framework Core 6.0
- SQL Server
- ASP.NET Core Web API
- Swagger/OpenAPI

## Cài đặt

### Yêu cầu
- .NET 6 SDK hoặc cao hơn
- SQL Server (Local hoặc Remote)

### Bước 1: Cài đặt Dependencies
```bash
dotnet restore
```

### Bước 2: Cập nhật chuỗi kết nối
Chỉnh sửa `appsettings.json` và thay đổi `DefaultConnection`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=HotelManagementDB;User Id=sa;Password=YOUR_PASSWORD;Encrypt=false;"
}
```

### Bước 3: Chạy Migration
```bash
dotnet ef database update
```

### Bước 4: Chạy ứng dụng
```bash
dotnet run
```

Ứng dụng sẽ chạy tại `https://localhost:7000` (hoặc port tương tự)

## API Endpoints

### Hotels
- `GET /api/hotels` - Lấy tất cả khách sạn
- `GET /api/hotels/{id}` - Lấy khách sạn theo ID
- `POST /api/hotels` - Tạo khách sạn mới
- `PUT /api/hotels/{id}` - Cập nhật khách sạn
- `DELETE /api/hotels/{id}` - Xóa khách sạn

### Rooms
- `GET /api/rooms` - Lấy tất cả phòng
- `GET /api/rooms/{id}` - Lấy phòng theo ID
- `GET /api/rooms/available?checkIn=2024-05-01&checkOut=2024-05-05` - Lấy phòng trống
- `POST /api/rooms` - Tạo phòng mới
- `PUT /api/rooms/{id}` - Cập nhật phòng
- `DELETE /api/rooms/{id}` - Xóa phòng

### Guests
- `GET /api/guests` - Lấy tất cả khách
- `GET /api/guests/{id}` - Lấy khách theo ID
- `POST /api/guests` - Tạo khách mới
- `PUT /api/guests/{id}` - Cập nhật khách
- `DELETE /api/guests/{id}` - Xóa khách

### Bookings
- `GET /api/bookings` - Lấy tất cả đặt phòng
- `GET /api/bookings/{id}` - Lấy đặt phòng theo ID
- `GET /api/bookings/guest/{guestId}` - Lấy đặt phòng của khách
- `POST /api/bookings` - Tạo đặt phòng mới
- `PUT /api/bookings/{id}` - Cập nhật đặt phòng
- `POST /api/bookings/{id}/cancel` - Hủy đặt phòng
- `DELETE /api/bookings/{id}` - Xóa đặt phòng

### Room Types
- `GET /api/roomtypes` - Lấy tất cả loại phòng
- `GET /api/roomtypes/{id}` - Lấy loại phòng theo ID
- `POST /api/roomtypes` - Tạo loại phòng mới
- `PUT /api/roomtypes/{id}` - Cập nhật loại phòng
- `DELETE /api/roomtypes/{id}` - Xóa loại phòng

## Cấu trúc Dự án

```
HotelManagementAPI/
├── Models/           # Entity models
├── Controllers/      # API controllers
├── Services/         # Business logic services
├── Repositories/     # Data access layer
├── Data/            # DbContext và migrations
├── Program.cs       # Startup configuration
└── appsettings.json # Configuration files
```

## Tạo Migration

Khi thay đổi Models, chạy:
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

## Swagger Documentation

Truy cập Swagger UI tại: `https://localhost:7000/swagger`

## Lưu ý

- Dữ liệu RoomType được seed sẵn khi tạo database (Single, Double, Suite)
- Kết nối SQL Server sử dụng Windows Authentication (Trusted Connection)
- CORS được bật cho tất cả origins để hỗ trợ phát triển
