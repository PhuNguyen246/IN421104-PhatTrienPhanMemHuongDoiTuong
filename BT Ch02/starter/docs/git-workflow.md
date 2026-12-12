# Câu 5 — Git, Conventional Commits, rebase và Pull Request

Thực hiện trong bản clone Git thật của repository, tại thư mục `starter` hoặc thư mục repository tùy cách tổ chức bài nộp. Không khởi tạo repository lồng bên trong nếu giảng viên đã cung cấp repository.

## 1. Tạo nhánh

```bash
git switch main
git pull origin main
git switch -c feature/solid-refactor
```

Nếu repository dùng `master` thay `main`, thay tên nhánh tương ứng.

## 2. Tạo tối thiểu 5 commit có ý nghĩa

```bash
git add starter/docs/solid-analysis.md
git commit -m "docs: analyze SOLID violations"

git add starter/Ch02.Refactor/Domain starter/Ch02.Refactor/Repositories
git commit -m "refactor: extract domain and repositories"

git add starter/Ch02.Refactor/Notifications starter/Ch02.Refactor/Logging starter/Ch02.Refactor/Services
 git commit -m "refactor: separate services behind interfaces"

git add starter/Ch02.Refactor/Patterns starter/Ch02.Refactor/Program.cs
git commit -m "feat: apply factory decorator strategy and observer"

git add starter/Ch02.Refactor.Tests
 git commit -m "test: add domain and pattern unit tests"

git add starter/README.md starter/docs/git-workflow.md
git commit -m "docs: add setup and submission guide"
```

Chỉnh các đường dẫn `starter/...` theo vị trí thực tế của project trong repository. Nếu bạn đang đứng ngay trong thư mục `starter`, bỏ tiền tố `starter/` khỏi các lệnh `git add`.

## 3. Kiểm tra và rebase

```bash
git status
git log --oneline --decorate -8
git fetch origin
git rebase origin/main
```

Nếu conflict: sửa các file có dấu xung đột, chạy `git add <file>` rồi `git rebase --continue`. Có thể hủy rebase bằng `git rebase --abort` nếu cần quay lại trạng thái trước khi rebase.

## 4. Push và mở Pull Request

```bash
git push -u origin feature/solid-refactor
```

Mở GitHub → Pull requests → New pull request. Base chọn `main`, compare chọn `feature/solid-refactor`. Mô tả PR nên có: **What changed**, **Why**, **How to test**, kết quả `dotnet test`, và checklist SOLID/4 patterns.

Nếu đã push nhánh trước đó rồi mới rebase, có thể cần `git push --force-with-lease` cho nhánh cá nhân. Không dùng force push lên nhánh chung.
