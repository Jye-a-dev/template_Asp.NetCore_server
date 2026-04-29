# Repositories

## English
This folder contains repository interfaces and implementations for user persistence. Repositories hide EF Core database access from services.

Current usage:
- `IUserRepository` defines available user data operations.
- `UserRepository` implements those operations using `AppDbContext`.

## Tiếng Việt
Thư mục này chứa interface và implementation repository để lưu/truy xuất dữ liệu user. Repository che giấu phần truy cập database bằng EF Core khỏi service.

Hiện đang dùng:
- `IUserRepository` định nghĩa các thao tác dữ liệu user.
- `UserRepository` triển khai các thao tác đó bằng `AppDbContext`.
