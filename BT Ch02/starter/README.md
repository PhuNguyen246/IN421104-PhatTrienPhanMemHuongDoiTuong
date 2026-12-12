# IN4211 Ch02 — Refactoring EduHub (đã hoàn thiện)

Project được hoàn thiện trực tiếp trên cấu trúc `starter`, giữ nguyên tên solution và project:

- `Ch02.Refactor.sln`
- `Ch02.Refactor/Ch02.Refactor.csproj`
- `Ch02.Refactor.Tests/Ch02.Refactor.Tests.csproj`

## 1. Chạy project

Cài .NET SDK tương thích với `net10.0`, mở Terminal tại thư mục `starter`, sau đó chạy:

```bash
dotnet restore Ch02.Refactor.sln
dotnet build Ch02.Refactor.sln
dotnet test Ch02.Refactor.sln
dotnet run --project Ch02.Refactor/Ch02.Refactor.csproj
```

## 2. Các phần đã hoàn thiện

- Câu 1: `docs/solid-analysis.md` phân tích các vi phạm SOLID trong `ClubManager` gốc.
- Câu 2: tách nghiệp vụ thành `ClubService`, `EventService`, `ReportService`; các phụ thuộc được truyền qua interface.
- Câu 3: Factory tạo kênh thông báo; Decorator ghi log repository; Strategy xuất báo cáo Console/CSV; Observer thông báo khi tạo sự kiện.
- Câu 4: xUnit AAA cho Domain và Design Patterns (hơn 6 test).
- Câu 5: hướng dẫn Git nằm trong `docs/git-workflow.md`.

## 3. Git và Pull Request

Đọc `docs/git-workflow.md`. Lưu ý: file ZIP không thể tạo commit/rebase/Pull Request trên repository GitHub của bạn thay bạn; các bước đó phải chạy trong repository đã clone và push lên GitHub.
