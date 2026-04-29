# Middlewares

## English
This folder contains custom ASP.NET Core middleware. Middleware runs in the HTTP request pipeline and is useful for cross-cutting behavior.

Current usage:
- `GlobalExceptionMiddleware` catches unhandled exceptions and converts them into consistent JSON API responses.

## Tiếng Việt
Thư mục này chứa middleware tùy chỉnh của ASP.NET Core. Middleware chạy trong pipeline xử lý HTTP request và phù hợp cho các xử lý dùng toàn hệ thống.

Hiện đang dùng:
- `GlobalExceptionMiddleware` bắt các exception chưa được xử lý và chuyển chúng thành JSON response thống nhất.
