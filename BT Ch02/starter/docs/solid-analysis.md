# Câu 1 — Phân tích vi phạm SOLID trong ClubManager gốc

Phân tích dựa trên `ClubManager.cs` ban đầu trong starter (trước khi refactor). File này đã được thay khỏi project chạy; các ví dụ dưới đây ghi lại hành vi và vị trí tương ứng của bản gốc.

## 1. SRP — Single Responsibility Principle

**Vị trí:** `CreateClub`, `AddMemberToClub`, `CreateEvent`, `PrintClubReport`.

**Vi phạm:** `ClubManager` vừa kiểm tra dữ liệu, quản lý danh sách, lưu log vào file, gửi thông báo, tạo sự kiện và tạo báo cáo.

**Hậu quả:** Một thay đổi ở cách gửi email, cách ghi log hoặc cách xuất báo cáo đều có thể buộc sửa cùng một class; khó kiểm thử độc lập.

**Khắc phục:** Tách `ClubService`, `EventService`, `ReportService`, repository, logger và notification service.

## 2. OCP — Open/Closed Principle

**Vị trí:** `CreateClub` kiểm tra `presidentEmail.Contains("@gmail.com")`, `else if` Yahoo; `AddMemberToClub` gọi cố định email và Slack; `PrintClubReport` chỉ in Console.

**Vi phạm:** Thêm kênh SMS hoặc định dạng CSV đòi hỏi sửa các method hiện có.

**Hậu quả:** Logic cũ dễ bị ảnh hưởng khi mở rộng.

**Khắc phục:** `INotificationServiceFactory` + `NotificationChannel`, và `IReportStrategy` với `ConsoleReportStrategy`/`CsvReportStrategy`.

## 3. DIP — Dependency Inversion Principle

**Vị trí:** gọi trực tiếp `File.AppendAllText`, `Console.WriteLine` bên trong nghiệp vụ.

**Vi phạm:** Logic cấp cao phụ thuộc trực tiếp vào cách ghi file/console thay vì abstraction.

**Hậu quả:** Khó thay logger, khó mock trong unit test và khó chuyển sang hạ tầng khác.

**Khắc phục:** Dùng `IAppLogger`, `INotificationService` và truyền dependency qua constructor.

## 4. ISP — Interface Segregation Principle / phụ thuộc quá rộng

**Vị trí:** `ClubManager` tự quản lý cả `_clubs`, `_members` và cung cấp mọi chức năng trong một API lớn.

**Vi phạm thiết kế:** Các nghiệp vụ báo cáo, sự kiện và CLB bị ghép chặt với cùng một class lưu trữ; không có abstraction nhỏ theo chức năng.

**Hậu quả:** Thành phần chỉ cần dữ liệu CLB vẫn bị phụ thuộc vào logic thành viên, sự kiện và thông báo.

**Khắc phục:** Chia thành `IClubRepository`, `IMemberRepository`, `IEventRepository` cùng `IClubService`, `IEventService`, `IReportService`.

## 5. Tách quy tắc Domain (hỗ trợ SRP)

**Vị trí:** validation tên CLB và giới hạn 50 thành viên được thực hiện trong `ClubManager`.

**Vi phạm:** Quy tắc nghiệp vụ không nằm cạnh mô hình Domain sở hữu quy tắc đó.

**Khắc phục:** `Club.Create` kiểm tra tên và `Club.HasRoom` kiểm tra giới hạn thành viên; `Event.Register`/`CheckIn` quản lý quy tắc đăng ký và check-in.

## Mapping sau refactor

| Yêu cầu | Thành phần |
|---|---|
| Lưu trữ CLB/thành viên/sự kiện | `IClubRepository`, `IMemberRepository`, `IEventRepository` |
| Nghiệp vụ riêng biệt | `ClubService`, `EventService`, `ReportService` |
| Factory | `NotificationServiceFactory` |
| Decorator | `LoggingClubRepository` |
| Strategy | `ConsoleReportStrategy`, `CsvReportStrategy` |
| Observer | `IEventObserver`, `EmailNotifier`, `LogNotifier` |
