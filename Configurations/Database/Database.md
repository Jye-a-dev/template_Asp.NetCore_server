# Database

## English
This folder contains database setup code. It registers `AppDbContext` and configures the database provider used by the application.

Current setup:
- Uses EF Core InMemory database so the API can run immediately without installing SQL Server or PostgreSQL.
- Later, this folder is the right place to switch to SQL Server, PostgreSQL, MySQL, or another provider.

## Tiếng Việt
Thư mục này chứa code cấu hình database. Nó đăng ký `AppDbContext` và cấu hình database provider mà ứng dụng sử dụng.

Cấu hình hiện tại:
- Dùng EF Core InMemory database để API chạy ngay mà không cần cài SQL Server hoặc PostgreSQL.
- Sau này, đây là nơi phù hợp để đổi sang SQL Server, PostgreSQL, MySQL hoặc provider khác.
