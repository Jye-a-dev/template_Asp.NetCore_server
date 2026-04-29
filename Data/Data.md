# Data

## English
The `Data` folder contains database access infrastructure shared by the application. It is the home of the EF Core `DbContext` and migration history.

Current usage:
- `AppDbContext` defines database sets and entity configuration.
- `Migrations` is reserved for EF Core migration files when using a real relational database.

## Tiếng Việt
Thư mục `Data` chứa hạ tầng truy cập database dùng chung cho ứng dụng. Đây là nơi đặt EF Core `DbContext` và lịch sử migration.

Hiện đang dùng:
- `AppDbContext` định nghĩa các `DbSet` và cấu hình entity.
- `Migrations` dành cho các file migration của EF Core khi dùng database quan hệ thật.
