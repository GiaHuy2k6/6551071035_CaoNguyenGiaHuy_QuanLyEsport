# Esport Gaming — Hệ thống Quản lý Giải đấu Esport

## Thông tin sinh viên
- **Họ và tên:** Cao Nguyễn Gia Huy
- **MSSV:** 6551071035
- **Môn học:** Thực hành Lập trình Trực quan (THLTTQ)

## Mô tả ngắn gọn
**Esport Gaming** là ứng dụng desktop viết bằng C# Windows Forms (.NET 10) nhằm hỗ trợ quản lý toàn diện một giải đấu thể thao điện tử (Esport). Ứng dụng cho phép người dùng quản lý danh sách đội tuyển, tuyển thủ, lên lịch thi đấu, cập nhật kết quả trận đấu và theo dõi bảng xếp hạng một cách trực quan, nhanh chóng.

## Quy mô ứng dụng
- **Chức năng chính:** 4 chức năng
- **Số lượng màn hình (Form):** 4 Form

### Danh sách chức năng dự kiến
1. **Quản lý Đội tuyển:** Thêm, sửa, xóa và tìm kiếm thông tin các đội tuyển tham gia giải (mã đội, tên đội, viết tắt, khu vực, huấn luyện viên).
2. **Quản lý Tuyển thủ:** Thêm, sửa, xóa và lọc tuyển thủ theo đội tuyển hoặc vị trí thi đấu (mã tuyển thủ, tên thi đấu/IGN, họ tên, vị trí, đội chủ quản).
3. **Quản lý Lịch thi đấu & Kết quả:** Tạo cặp đấu giữa hai đội, thiết lập thời gian, thể thức (BO1/BO3/BO5) và cập nhật tỉ số sau khi trận đấu kết thúc.
4. **Bảng xếp hạng & Thống kê:** Tự động tổng hợp số trận thắng, thua, điểm số và sắp xếp thứ hạng các đội tuyển trong giải đấu.

### Danh sách Form / Màn hình dự kiến
1. **Màn hình chính (`FrmMain`):** Giao diện điều hướng trung tâm, hiển thị thông tin tổng quan giải đấu (tổng số đội, số tuyển thủ, số trận đấu) và menu chuyển đổi giữa các chức năng.
2. **Màn hình Quản lý Đội tuyển & Tuyển thủ (`FrmTeamPlayer`):** Quản lý thêm/sửa/xóa/tìm kiếm đội tuyển và danh sách tuyển thủ thuộc từng đội.
3. **Màn hình Quản lý Lịch thi đấu & Kết quả (`FrmMatch`):** Lập lịch các cặp đấu, theo dõi trạng thái trận đấu và nhập tỉ số kết quả.
4. **Màn hình Bảng xếp hạng & Thống kê (`FrmRanking`):** Hiển thị bảng xếp hạng tổng hợp các đội tuyển dựa trên kết quả thi đấu.

## Công nghệ sử dụng
- **Ngôn ngữ:** C#
- **Framework:** .NET 10.0 (Windows Forms)
- **Cơ sở dữ liệu:** SQLite kết hợp Entity Framework Core (`Microsoft.EntityFrameworkCore.Sqlite`)
- **IDE:** Visual Studio
