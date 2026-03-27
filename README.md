# TimViecPlus - Hệ thống Tuyển dụng

Dự án website tuyển dụng được xây dựng bằng ASP.NET Core MVC 9.0

## Cấu trúc dự án

### Models
- **ApplicationUser**: Mở rộng IdentityUser với các trường FullName, Phone, IsVerified
- **Job**: Thông tin việc làm
- **Company**: Thông tin công ty
- **Applicant**: Thông tin ứng viên
- **JobApplication**: Hồ sơ ứng tuyển
- Các Models khác: Location, Position, Salary, Experience, Level, JobCategory, JobSkill, etc.

### Controllers
- **HomeController**: Trang chủ hiển thị việc làm mới nhất
- **JobsController**: Danh sách việc làm, tìm kiếm, chi tiết
- **AccountController**: Đăng ký, đăng nhập, quên mật khẩu

### Areas
- **Admin**: Quản trị hệ thống (Dashboard, quản lý việc làm, danh mục, người dùng)
- **Employer**: Nhà tuyển dụng (Dashboard, đăng tin, quản lý ứng viên)
- **Candidate**: Ứng viên (Dashboard, hồ sơ, CV đã nộp)

## Cài đặt và chạy

1. **Cấu hình Database**
   - Cập nhật connection string trong `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.;Database=QLJob;User Id=sa;Password=thanhhau10a11;TrustServerCertificate=True;"
   }
   ```

2. **Chạy Migrations** (nếu cần tạo database mới):
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

3. **Chạy ứng dụng**:
   ```bash
   dotnet run
   ```

## Tính năng đã hoàn thành

✅ Đăng ký/Đăng nhập người dùng
✅ Phân quyền (Admin, Employer, Candidate)
✅ Trang chủ hiển thị việc làm
✅ Tìm kiếm và lọc việc làm
✅ Chi tiết việc làm
✅ Dashboard cho Admin, Employer, Candidate
✅ Quản lý hồ sơ ứng viên

## Tính năng cần hoàn thiện

- [ ] CRUD đầy đủ cho Jobs trong Admin và Employer
- [ ] Quản lý danh mục (JobCategory, Location, Position, etc.) trong Admin
- [ ] Đăng tin tuyển dụng cho Employer (form đa tab)
- [ ] Upload và quản lý CV cho Candidate
- [ ] Nộp hồ sơ ứng tuyển
- [ ] Xem và tải CV cho Employer
- [ ] Hệ thống thông báo và phản hồi
- [ ] Quên mật khẩu và xác thực email
- [ ] Quản lý tài khoản người dùng trong Admin

## Công nghệ sử dụng

- ASP.NET Core MVC 9.0
- Entity Framework Core 9.0
- ASP.NET Core Identity
- SQL Server
- Bootstrap 5
- jQuery

## Database

Database: QLJob
- Sử dụng database schema từ file SQL script đã cung cấp
- Các bảng chính: tb_Job, tb_Company, tb_Applicant, tb_JobApplication, etc.

## Ghi chú

- Dự án sử dụng .NET 9.0
- Cần cấu hình đúng connection string để kết nối database
- Roles sẽ được tự động tạo khi ứng dụng chạy lần đầu (Admin, Employer, Candidate)
