# EmployeeAPI - ASP.NET Core 5.0 Web API

## Cấu trúc dự án

```
EmployeeAPI/
├── Controllers/
│   └── EmployeesController.cs   ← Xử lý các HTTP request
├── Data/
│   └── AppDbContext.cs          ← Entity Framework DbContext
├── DTOs/
│   └── EmployeeDTO.cs           ← Data Transfer Object (dữ liệu đầu vào)
├── Models/
│   └── Employee.cs              ← Model entity
├── appsettings.json             ← Cấu hình chuỗi kết nối SQL Server
├── Program.cs
├── Startup.cs                   ← Cấu hình Swagger, EF Core
└── EmployeeAPI.csproj           ← .NET 5.0 + các package
```

## Hướng dẫn chạy

### 1. Mở dự án
Mở file `EmployeeAPI.csproj` bằng Visual Studio 2019/2022.

### 2. Cấu hình chuỗi kết nối
Mở `appsettings.json`, sửa `DefaultConnection` cho phù hợp:

```json
"DefaultConnection": "Server=.;Database=EmployeeDB;Trusted_Connection=True;"
```

- `Server=.` → SQL Server local (thay bằng tên server nếu cần)
- `Database=EmployeeDB` → tên database sẽ được tạo tự động

### 3. Tạo Migration và cập nhật Database

Mở **Package Manager Console** (Tools → NuGet Package Manager → Package Manager Console):

```powershell
Add-Migration InitialCreate
Update-Database
```

Hoặc dùng **dotnet CLI**:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Chạy ứng dụng
Nhấn `F5` hoặc `Ctrl+F5`. Swagger UI sẽ mở tự động tại: `https://localhost:{port}`

---

## Các API Endpoint

| Method | URL | Chức năng |
|--------|-----|-----------|
| GET | `/api/employees` | Lấy danh sách nhân viên |
| GET | `/api/employees/{id}` | Lấy thông tin nhân viên theo Id |
| POST | `/api/employees` | Thêm nhân viên mới |
| PUT | `/api/employees/{id}` | Cập nhật nhân viên |
| DELETE | `/api/employees/{id}` | Xóa nhân viên |

---

## Ví dụ JSON

### POST / PUT - Thêm hoặc cập nhật nhân viên

```json
{
  "fullName": "Nguyễn Văn A",
  "email": "nguyenvana@example.com",
  "salary": 15000000
}
```

### Validation (kiểm tra hợp lệ)
- `fullName`: không được để trống
- `email`: không được để trống, phải đúng định dạng email
- `salary`: phải lớn hơn 0

---

## Kiểm tra API
Sử dụng **Swagger** (giao diện web tự động) hoặc **Postman**.
