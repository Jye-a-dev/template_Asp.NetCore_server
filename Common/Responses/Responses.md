# Responses

## English
This folder contains shared API response models. These models keep successful and failed responses consistent across controllers.

Current usage:
- `ApiResponse<T>` wraps response data with `success`, `message`, `data`, and `errors`.

## Tiếng Việt
Thư mục này chứa các model response dùng chung cho API. Các model này giúp response thành công và thất bại có format nhất quán giữa các controller.

Hiện đang dùng:
- `ApiResponse<T>` bọc dữ liệu trả về với các trường `success`, `message`, `data` và `errors`.
