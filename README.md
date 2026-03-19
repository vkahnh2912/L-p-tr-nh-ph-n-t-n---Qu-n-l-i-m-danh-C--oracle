# 🎓 HỆ THỐNG QUẢN LÝ ĐIỂM DANH
### Tác giả: Vũ Trọng Khánh | C# WinForms + Oracle Database

---

## 📁 CẤU TRÚC DỰ ÁN

```
QuanLyDiemDanh/
│
├── Program.cs              → Điểm khởi động ứng dụng
├── DatabaseHelper.cs       → Kết nối Oracle + tạo bảng tự động
├── FormMenu.cs             → Form chính (Dashboard + Navigation)
├── FormSinhVien.cs         → Quản lý Sinh Viên (CRUD + DataGridView)
├── FormDiemDanh.cs         → Điểm danh (chọn lớp, điểm danh theo hàng)
├── OtherForms.cs           → FormMonHoc, FormGiaoVien, FormLopKhoa, FormBaoCao
├── DatabaseSetup.sql       → Script SQL tạo CSDL Oracle
└── QuanLyDiemDanh.csproj   → File dự án .NET 6
```

---

## 🗄️ CƠ SỞ DỮ LIỆU ORACLE - THIẾT KẾ

### Sơ đồ quan hệ:

```
KHOA (1) ─────< LOP (1) ─────< SINH_VIEN
  │                                 │
  └─< MON_HOC                       │
  │                             DIEM_DANH >─── LICH_HOC
  └─< GIAO_VIEN ───────────────────/
```

### Các bảng chính:

| Bảng        | Mô tả               | Khóa chính |
|-------------|---------------------|------------|
| KHOA        | Quản lý khoa/bộ môn | MA_KHOA    |
| LOP         | Lớp học             | MA_LOP     |
| SINH_VIEN   | Thông tin sinh viên | MA_SV      |
| MON_HOC     | Môn học             | MA_MON     |
| GIAO_VIEN   | Giáo viên           | MA_GV      |
| LICH_HOC    | Lịch học            | MA_LICH    |
| DIEM_DANH   | Bảng điểm danh      | MA_DD      |

---

## ⚙️ CÀI ĐẶT & CHẠY ỨNG DỤNG

### Bước 1: Cài đặt Oracle Database
- Cài Oracle XE (Express Edition) hoặc Oracle 19c
- Tạo user: `system` / password: `oracle123`
- Hoặc thay đổi trong `DatabaseHelper.cs`:
  ```csharp
  private static string connectionString = 
      "User Id=YOUR_USER;Password=YOUR_PASS;Data Source=localhost:1521/XE;";
  ```

### Bước 2: Cài .NET SDK
```
https://dotnet.microsoft.com/download/dotnet/6.0
```
Tải .NET 6.0 SDK (Windows)

### Bước 3: Restore packages & Build
```bash
cd QuanLyDiemDanh
dotnet restore
dotnet build
dotnet run
```

### Bước 4: Tạo bảng tự động
- Khi khởi động lần đầu, ứng dụng tự tạo tất cả bảng Oracle
- Dữ liệu mẫu được thêm tự động (khoa, lớp, sinh viên, môn học)

---

## 🎨 GIAO DIỆN (DARK THEME)

### Bảng màu:
- **Nền chính**: `#0F172A` (Dark Navy)
- **Surface**: `#1E293B` (Slate)  
- **Accent SV**: `#38BDF8` (Sky Blue)
- **Accent DD**: `#F59E0B` (Amber)
- **Accent MH**: `#A855F7` (Purple)
- **Accent GV**: `#FB7185` (Pink)
- **Thành công**: `#10B981` (Emerald)
- **Lỗi**: `#EF4444` (Red)

### Các form:
| Form        | Màu Accent | Chức năng |
|-------------|------------|-----------|
| Menu        | Sky Blue   | Dashboard, Navigation |
| Sinh Viên   | Sky Blue   | CRUD + Tìm kiếm + DataGridView |
| Điểm Danh   | Amber      | Điểm danh theo lớp, lưu lịch sử |
| Môn Học     | Purple     | Quản lý môn học |
| Giáo Viên   | Pink       | Quản lý giáo viên |
| Lớp & Khoa  | Emerald    | Xem danh sách lớp/khoa |
| Báo Cáo     | Sky Blue   | Thống kê, báo cáo tổng hợp |

---

## 🔧 CHỨC NĂNG ĐẦY ĐỦ

### Form Sinh Viên:
- ✅ **THÊM** sinh viên mới
- ✅ **SỬA** thông tin sinh viên
- ✅ **XÓA** sinh viên (có xác nhận)
- ✅ **TÌM KIẾM** theo mã, tên, email
- ✅ **TẢI LẠI** danh sách
- ✅ **DataGridView** hiển thị đẹp, màu sắc xen kẽ
- ✅ Click vào hàng → tự điền form

### Form Điểm Danh:
- ✅ Chọn **Lớp + Môn học + Ngày**
- ✅ Tải danh sách sinh viên của lớp
- ✅ Dropdown chọn **Có mặt / Vắng mặt / Muộn / Phép**
- ✅ Ghi chú cho từng sinh viên
- ✅ **LƯU** toàn bộ điểm danh một lúc
- ✅ Xem **lịch sử điểm danh** theo màu trạng thái

### Form Báo Cáo:
- ✅ Thống kê tổng hợp theo sinh viên
- ✅ Thống kê vắng mặt theo lớp
- ✅ Danh sách điểm danh hôm nay
- ✅ Cards thống kê nhanh (tổng SV, có mặt, vắng mặt...)

---

## 📝 GHI CHÚ QUAN TRỌNG

1. **Kết nối Oracle**: Đảm bảo Oracle đang chạy trên máy trước khi mở app
2. **Oracle XE**: Mặc định port 1521, SID: XE
3. **NuGet Package**: `Oracle.ManagedDataAccess.Core` v23.5.1
4. **.NET Framework**: Dùng .NET 6.0 Windows (có WinForms)
5. **Encoding**: Lưu tất cả file với encoding **UTF-8 BOM** để hiển thị đúng tiếng Việt

---

## 👨‍💻 THÔNG TIN TÁC GIẢ

**Vũ Trọng Khánh**  
Hệ thống Quản lý Điểm danh  
C# WinForms + Oracle Database  
© 2025
