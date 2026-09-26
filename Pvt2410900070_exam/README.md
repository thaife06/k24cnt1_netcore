# Pvt2410900070_exam

Bài đánh giá giữa học phần môn .NET của **Phạm Văn Thái – MSSV 2410900070**.

## Công nghệ

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core 10
- Microsoft SQL Server / LocalDB
- Bootstrap + CSS

## Chức năng đã làm

1. CSDL `Pvt2410900070_Db` và bảng `PvtStudent`.
2. Trang `Home`.
3. Trang thông tin sinh viên: `HomeController -> PvtAbout`.
4. Menu Layout có link **Thông tin sinh viên** và **Danh sách sinh viên**.
5. CRUD `PvtStudent`: Index, Details, Create, Edit, Delete.
6. Giao diện Bootstrap + CSS.

## Cách chạy

### Bước 1: Tạo CSDL

Mở SQL Server Management Studio hoặc SQL Server Object Explorer trong Visual Studio, sau đó chạy file:

`PvtStudent_2410900070_Db.sql`

Script sẽ tạo database `Pvt2410900070_Db`, bảng `PvtStudent` và một dữ liệu mẫu là Phạm Văn Thái.

### Bước 2: Kiểm tra connection string

File `Pvt2410900070_exam/appsettings.json` đang dùng:

`Server=(localdb)\\MSSQLLocalDB;Database=Pvt2410900070_Db;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

Nếu máy dùng SQL Server Express hoặc SQL Server instance khác, đổi phần `Server=` cho phù hợp.

### Bước 3: Mở Visual Studio

Mở file solution/project `Pvt2410900070_exam.slnx` hoặc `Pvt2410900070_exam.csproj`, chờ NuGet restore, sau đó chạy bằng HTTPS.

## Đường dẫn chính

- Trang chủ: `/Home/Index`
- Thông tin sinh viên: `/Home/PvtAbout`
- Danh sách sinh viên: `/Student/Index`
## Menu hoạt động
- **Quản lý sinh viên**: mở trang CRUD sinh viên.
- **Danh sách sinh viên**: mở trực tiếp danh sách và các chức năng Xem/Sửa/Xóa/Thêm.
- **Thông tin sinh viên**: mở trang `PvtAbout`.

Nếu database chưa được tạo, ứng dụng có `EnsureCreated()` để tự tạo database theo model. Tuy nhiên khi nộp bài vẫn nên chạy file `PvtStudent_2410900070_Db.sql` để thể hiện đúng yêu cầu tạo CSDL bằng SQL Server.

