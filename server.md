# server

## English
This is the root folder of the ASP.NET Core Web API project. It contains the application entry point, project file, environment settings, HTTP test file, and the main source folders.

Main responsibilities:
- `Program.cs` wires the application together: services, middleware, routing, CORS, OpenAPI, and modules.
- `server.csproj` defines the target framework and NuGet dependencies.
- `appsettings.json` and `appsettings.Development.json` store configuration values.
- `server.http` contains sample requests for quickly testing the API.

## Tiếng Việt
Đây là thư mục gốc của dự án ASP.NET Core Web API. Nó chứa điểm khởi động ứng dụng, file project, cấu hình môi trường, file test HTTP và các thư mục mã nguồn chính.

Nhiệm vụ chính:
- `Program.cs` kết nối toàn bộ ứng dụng: service, middleware, routing, CORS, OpenAPI và các module.
- `server.csproj` khai báo framework đang dùng và các package NuGet.
- `appsettings.json` và `appsettings.Development.json` lưu các giá trị cấu hình.
- `server.http` chứa các request mẫu để test API nhanh.
