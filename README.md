# Hotel Management System

Ứng dụng desktop quản lý khách sạn viết bằng **C# Windows Forms** và **SQL Server LocalDB**. Hệ thống có hai nhóm người dùng: **nhân viên** (quản lý phòng, đặt phòng, dịch vụ, hoá đơn, tài khoản, báo cáo) và **khách hàng** (xem phòng trống, đặt phòng, đặt dịch vụ, xem hoá đơn).

![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows&logoColor=white)
![Language](https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white)
![Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Database](https://img.shields.io/badge/Database-SQL%20Server%20LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)

<!-- Thêm ảnh chụp màn hình ở đây, ví dụ:
## Ảnh minh họa
| Dashboard | Quản lý phòng | Đặt phòng | Hoá đơn |
|---|---|---|---|
| ![](docs/dashboard.png) | ![](docs/rooms.png) | ![](docs/reservation.png) | ![](docs/invoice.png) |
-->

## Tính năng

### Chung
- Đăng nhập theo vai trò: tài khoản **nhân viên** vào màn hình quản trị, tài khoản **khách** vào màn hình đặt phòng. Tài khoản bị khoá không đăng nhập được.
- Khách tự tạo tài khoản (tên đăng nhập tối thiểu 6 ký tự, kiểm tra trùng tên).

### Dành cho nhân viên
- **Dashboard:** thống kê tổng số phòng, số phòng đang sử dụng, tổng số khách, tổng doanh thu; biểu đồ doanh thu theo tháng, tỉ lệ trạng thái phòng, top 5 loại phòng được đặt nhiều nhất, top 5 dịch vụ được dùng nhiều nhất.
- **Quản lý phòng:** hiển thị sơ đồ phòng theo màu trạng thái (trống, đang sử dụng, đang dọn dẹp), lọc theo loại phòng và trạng thái. Menu chuột phải trên từng phòng cho phép xem thông tin kèm dịch vụ đã đặt, đặt dịch vụ cho khách, trả phòng, xác nhận dọn dẹp xong và xoá phòng. Chỉ trả phòng được khi khách đã thanh toán đủ, và chỉ xoá được phòng chưa từng có lượt đặt.
- **Đặt phòng:** chọn loại phòng, chọn phòng trống, nhập thông tin khách. Có kiểm tra dữ liệu đầu vào (CCCD 12 số, số điện thoại 10 số bắt đầu bằng 0, email, địa chỉ, ngày nhận phòng không ở quá khứ, ở tối thiểu 1 đêm) và phát hiện CCCD đã tồn tại nhưng khác tên. Toàn bộ quá trình tạo khách, tạo đặt phòng, cập nhật trạng thái phòng, tính tiền phòng và tạo hoá đơn chạy trong một **transaction**.
- **Loại phòng:** thêm, sửa, xoá (tên, giá, số khách tối đa). Xoá loại phòng sẽ xoá cả các phòng thuộc loại đó, thực hiện trong transaction.
- **Dịch vụ:** thêm, sửa, xoá dịch vụ kèm mô tả, giá và hình ảnh.
- **Hoá đơn:** danh sách hoá đơn, tìm theo tên khách hoặc số phòng, xem chi tiết (tiền phòng, tiền dịch vụ, số tiền đã thanh toán) và thanh toán toàn bộ hoá đơn. Tiền dịch vụ tự cộng dồn vào hoá đơn mỗi khi đặt dịch vụ.
- **Tài khoản:** tạo, sửa, xoá, tìm kiếm tài khoản và phân vai trò nhân viên hoặc khách.
- **Nhập và xuất Excel:** xuất toàn bộ dữ liệu ra file `.xlsx` (mỗi bảng một sheet); nhập dữ liệu từ file Excel, có chuẩn hoá số điện thoại, CCCD và chuyển đổi chữ tiếng Việt bị lỗi font.

### Dành cho khách
- Xem danh sách phòng trống dưới dạng thẻ, lọc theo loại phòng, đặt phòng trực tiếp. Thông tin khách được điền sẵn nếu đã có hồ sơ.
- Đặt dịch vụ cho phòng mình đang ở, xem dịch vụ kèm hình ảnh, mô tả và giá.
- Xem hoá đơn của mình.

## Công nghệ sử dụng

| Thành phần | Chi tiết |
|---|---|
| Ngôn ngữ | C# |
| Nền tảng | .NET Framework 4.7.2, Windows Forms |
| Cơ sở dữ liệu | SQL Server LocalDB (file `QLKS.mdf`), ADO.NET (`System.Data.SqlClient`) |
| Biểu đồ | `System.Windows.Forms.DataVisualization` (Chart control) |
| Excel | Microsoft Office Interop (COM) |
| Công cụ | Visual Studio |

## Kiến trúc và cấu trúc dự án

Màn hình quản trị (`FormDashboard`) đóng vai trò khung chính, các chức năng được nhúng vào panel nội dung dưới dạng form con. Dashboard tách thành hai lớp `DashboardDAL` và `DashboardBUS`; các form còn lại truy vấn qua lớp tiện ích `Class_QLKS` (tạo kết nối, tải dữ liệu, lấy giá trị đơn, chặn nhập ký tự không phải số). Các câu lệnh có điều kiện đều dùng tham số hoá (`SqlParameter`).

```
Hotel-Management-WinForms/
├── Login/         # FormLogin, FormCAGuest (khách tự tạo tài khoản)
├── Dashboard/     # FormDashboard (khung chính + thống kê, biểu đồ)
├── Room/          # FormRooms, FormAddRoom, FormOrderService
├── Roomtype/      # FormRoomType, FormAddRoomType, FormEditRoomType
├── Reservation/   # FormReservation
├── Service/       # FormService, FormAddService, FormEditService
├── Invoice/       # FormInvoice, FormInvoiceDetail
├── Account/       # FormAccount, FormCreateAccount, FormEditAccount
├── ImportExport/  # FormImEx (nhập/xuất Excel)
├── Guest/         # FormGuest, FormServiceGuest, FormInvoiceGuest
├── Class_QLKS.cs  # Kết nối và truy vấn dùng chung
├── DashboardDAL.cs, DashboardBUS.cs
└── Program.cs     # Điểm vào, mở FormLogin
```

## Mô hình dữ liệu

Cơ sở dữ liệu `QLKS` gồm 8 bảng. Cấu trúc dưới đây được tổng hợp từ các câu truy vấn trong mã nguồn.

| Bảng | Các cột chính |
|---|---|
| `Account` | `AccountId`, `Username`, `Password`, `Role` (0 = khách, 1 = nhân viên), `Status` (1 = hoạt động, 0 = khoá), `CreatedAt` |
| `Guest` | `GuestId`, `FirstName`, `LastName`, `NationalID`, `Gender`, `PhoneNumber`, `Email`, `Address`, `AccountId` |
| `RoomType` | `RoomTypeId`, `Name`, `Price`, `MaxGuest` |
| `Room` | `RoomId`, `RoomNumber`, `RoomTypeId`, `RoomStatus` (0 = trống, 1 = đang sử dụng, 2 = đang dọn dẹp) |
| `Reservation` | `ReservationId`, `GuestId`, `RoomId`, `CheckIn`, `CheckOut`, `Status` (0 = đang ở, 1 = đã trả phòng) |
| `Service` | `ServiceId`, `ServiceName`, `Price`, `Description`, `ImageURL` |
| `Order` | `ServiceId`, `ReservationId`, `Quantity`, `OrderPrice` (có khoá tự tăng) |
| `Invoice` | `InvoiceId`, `ReservationId`, `RoomCharge`, `ServiceCharge`, `PaidAmount` |

## Cài đặt và chạy

**Yêu cầu:** Windows, Visual Studio (có workload *.NET desktop development*, đã kèm SQL Server LocalDB), .NET Framework 4.7.2, và Microsoft Excel nếu dùng chức năng nhập/xuất Excel.

1. Clone dự án:
   ```bash
   git clone https://github.com/NMT205/Hotel-Management-WinForms.git
   ```
2. Mở `Hotel-Management-WinForms.sln` bằng Visual Studio.
3. **Chuẩn bị cơ sở dữ liệu.** File `QLKS.mdf` không nằm trong repository (bị loại bởi `.gitignore`). Ứng dụng gắn file này từ thư mục chạy (`bin\Debug\QLKS.mdf`) qua LocalDB, nên bạn cần tự tạo cơ sở dữ liệu `QLKS` với các bảng ở mục trên và đặt vào dự án trước khi chạy. Cần có ít nhất một tài khoản `Role = 1` để đăng nhập với tư cách nhân viên.
4. Nhấn **F5** để build và chạy. Màn hình đầu tiên là đăng nhập.

## Hạn chế hiện tại và hướng phát triển

- **Mật khẩu:** đang lưu dạng văn bản thuần trong bảng `Account`. Hướng cải thiện là băm mật khẩu kèm salt (ví dụ PBKDF2 hoặc bcrypt).
- **Kiến trúc:** mới chỉ Dashboard tách lớp DAL/BUS, các form khác truy vấn trực tiếp. Có thể tái cấu trúc toàn bộ sang mô hình 3 lớp.
- **Nhập Excel:** thao tác nhập xoá toàn bộ dữ liệu hiện có trước khi nạp, nên cần thêm bước xác nhận hoặc sao lưu. Chức năng này cũng phụ thuộc Excel cài sẵn trên máy, có thể thay bằng thư viện đọc ghi `.xlsx` độc lập.
- **Cơ sở dữ liệu:** bổ sung script SQL tạo bảng và dữ liệu mẫu vào repository để người khác chạy được ngay.

## Tác giả

Bài tập lớn học phần LTTQ, nhóm 12.

<!-- Thêm tên các thành viên và vai trò của bạn trong nhóm, ví dụ:
- Nguyễn Văn A: phụ trách module Đặt phòng và Hoá đơn -->

Repository: [NMT205](https://github.com/NMT205)
