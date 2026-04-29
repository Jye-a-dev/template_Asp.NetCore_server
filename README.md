# ASP.NET Core Server Template

## Clone repo này

```bash
git clone https://github.com/Jye-a-dev/template_Asp.NetCore_server
```

Template khởi tạo cho backend REST API theo hướng module rõ ràng, dùng:

- .NET 10
- ASP.NET Core Web API
- ASP.NET Core Controllers
- Entity Framework Core
- EF Core InMemory database cho dev/test nhanh
- OpenAPI built-in của ASP.NET Core
- CORS configuration
- Dependency Injection mặc định của ASP.NET Core
- Cấu trúc module theo controller/service/repository/model/dto
- Placeholder cho common, config, database, auth, products và users
- File `.md` song ngữ trong từng folder chính để giải thích vai trò thư mục

Template này phù hợp khi bạn muốn bắt đầu nhanh với một REST API server C# rõ cấu trúc, dễ copy module, dễ test và dễ mở rộng khi dự án lớn hơn.

## 1. Project này đang setup theo kiểu nào?

Repo hiện tại là kiểu:

`C# + .NET 10 + ASP.NET Core Web API + Controllers + EF Core + InMemory Database`

Đây là setup phù hợp cho:

- REST API backend
- Backend cho React/Vue/Next client riêng
- Admin API
- Service nhỏ hoặc vừa
- Dự án cần cấu trúc module rõ ràng
- Dự án cần validation request bằng annotation
- Dự án cần database qua EF Core
- Team muốn dùng hệ sinh thái .NET
- Dự án có khả năng mở rộng thêm SQL Server, PostgreSQL, auth, exception handling và Swagger/OpenAPI UI

Hiện tại repo có module `Users` làm ví dụ thật. Module này đã có controller, service, repository, model, DTO và endpoint CRUD cơ bản.

## 2. Khi nào nên dùng từng kiểu setup .NET backend?

### ASP.NET Core Web API + Controllers

Đây là kiểu setup của repo này.

Dùng khi:

- muốn xây REST API truyền thống
- muốn cấu trúc rõ và dễ học
- cần controller/service/repository quen thuộc
- cần tích hợp database bằng EF Core
- cần framework phổ biến, nhiều tài liệu
- muốn chạy tốt cho dự án nhỏ, vừa và có thể mở rộng lớn hơn

### ASP.NET Core Minimal API

Dùng khi:

- API rất nhỏ
- muốn code ít file hơn
- endpoint đơn giản
- không cần tách controller rõ ràng
- làm prototype hoặc service nhỏ

Nếu mới học backend theo hướng dự án có cấu trúc lâu dài, Controllers dễ tổ chức hơn Minimal API.

### ASP.NET Core + EF Core

Dùng khi:

- database là phần chính của app
- muốn thao tác model/repository rõ ràng
- muốn EF Core tự mapping object sang table
- cần migration, LINQ query, tracking và transaction

### ASP.NET Core + Dapper

Dùng khi:

- muốn tự kiểm soát SQL nhiều hơn
- không muốn dùng ORM đầy đủ
- query phức tạp và cần tối ưu sát database
- team quen viết SQL trực tiếp

### NestJS hoặc Fastify

Nên dùng Node.js backend khi:

- team quen TypeScript hơn C#
- cần server nhẹ, khởi động nhanh
- dự án nhỏ hoặc realtime nhiều
- muốn ecosystem npm

Nên dùng ASP.NET Core khi:

- cần backend C# ổn định
- cần performance tốt
- cần transaction/database mạnh
- cần kiến trúc rõ ràng hơn
- team quen C# hoặc muốn học .NET backend bài bản

## 3. Cài và chạy project

### Yêu cầu

- .NET SDK 10
- Visual Studio, Rider, VS Code hoặc IDE C# bất kỳ

Kiểm tra .NET:

```bash
dotnet --version
```

### Restore dependency

```bash
dotnet restore
```

### Build project

```bash
dotnet build
```

### Chạy môi trường dev

Trên Windows/macOS/Linux:

```bash
dotnet run --launch-profile http
```

Hoặc chạy trực tiếp:

```bash
dotnet run
```

Nếu dùng Visual Studio:

```text
Open server.csproj -> chọn profile http -> Run
```

Nếu dùng VS Code:

```text
Mở terminal tại folder project -> dotnet run --launch-profile http
```

### Build production

```bash
dotnet publish -c Release
```

### Chạy file sau khi publish

```bash
dotnet bin/Release/net10.0/publish/server.dll
```

### Test nhanh bằng HTTP file

Repo có file:

```text
server.http
```

Bạn có thể dùng Visual Studio, Rider hoặc extension REST Client trong VS Code để gửi request.

## 4. URL mặc định

Sau khi chạy server bằng profile `http`, app mặc định chạy tại:

```text
http://localhost:5217
```

Các API hiện có:

```text
GET    http://localhost:5217/
GET    http://localhost:5217/api/users
GET    http://localhost:5217/api/users/{id}
POST   http://localhost:5217/api/users
PUT    http://localhost:5217/api/users/{id}
DELETE http://localhost:5217/api/users/{id}
```

OpenAPI document:

```text
http://localhost:5217/openapi/v1.json
```

Ví dụ tạo user:

```json
{
  "fullName": "Nguyen Van A",
  "email": "a@example.com"
}
```

## 5. Cấu trúc thư mục hiện tại

```text
server/
├─ server.md
├─ Program.cs
├─ appsettings.json
├─ appsettings.Development.json
├─ server.csproj
├─ server.http
├─ README.md
├─ Common/
│  ├─ Common.md
│  ├─ Constants/
│  │  ├─ Constants.md
│  │  └─ AppConstants.cs
│  ├─ Exceptions/
│  │  ├─ Exceptions.md
│  │  └─ NotFoundException.cs
│  ├─ Filters/
│  │  ├─ Filters.md
│  │  └─ ValidateModelAttribute.cs
│  ├─ Helpers/
│  │  ├─ Helpers.md
│  │  └─ DateTimeHelper.cs
│  ├─ Middlewares/
│  │  ├─ Middlewares.md
│  │  └─ GlobalExceptionMiddleware.cs
│  └─ Responses/
│     ├─ Responses.md
│     └─ ApiResponse.cs
├─ Configurations/
│  ├─ Configurations.md
│  ├─ Cors/
│  │  ├─ Cors.md
│  │  └─ CorsConfiguration.cs
│  ├─ Database/
│  │  ├─ Database.md
│  │  └─ DatabaseConfiguration.cs
│  └─ Swagger/
│     ├─ Swagger.md
│     └─ SwaggerConfiguration.cs
├─ Data/
│  ├─ Data.md
│  ├─ AppDbContext.cs
│  └─ Migrations/
│     ├─ Migrations.md
│     └─ .gitkeep
├─ Modules/
│  ├─ Modules.md
│  ├─ Auth/
│  │  ├─ Auth.md
│  │  ├─ AuthModule.cs
│  │  ├─ Controllers/
│  │  │  └─ Controllers.md
│  │  ├─ DTOs/
│  │  │  └─ DTOs.md
│  │  ├─ Models/
│  │  │  └─ Models.md
│  │  └─ Services/
│  │     └─ Services.md
│  ├─ Products/
│  │  ├─ Products.md
│  │  ├─ ProductsModule.cs
│  │  ├─ Controllers/
│  │  │  └─ Controllers.md
│  │  ├─ DTOs/
│  │  │  └─ DTOs.md
│  │  ├─ Models/
│  │  │  └─ Models.md
│  │  ├─ Repositories/
│  │  │  └─ Repositories.md
│  │  └─ Services/
│  │     └─ Services.md
│  └─ Users/
│     ├─ Users.md
│     ├─ UsersModule.cs
│     ├─ Controllers/
│     │  ├─ Controllers.md
│     │  └─ UsersController.cs
│     ├─ DTOs/
│     │  ├─ DTOs.md
│     │  ├─ CreateUserDto.cs
│     │  └─ UpdateUserDto.cs
│     ├─ Models/
│     │  ├─ Models.md
│     │  └─ User.cs
│     ├─ Repositories/
│     │  ├─ Repositories.md
│     │  ├─ IUserRepository.cs
│     │  └─ UserRepository.cs
│     └─ Services/
│        ├─ Services.md
│        ├─ IUserService.cs
│        └─ UserService.cs
└─ Properties/
   ├─ Properties.md
   └─ launchSettings.json
```

Ý nghĩa chính:

- `Common/`: code dùng chung cho toàn app
- `Constants/`: hằng số dùng chung
- `Exceptions/`: custom exception
- `Filters/`: filter xử lý request/controller
- `Helpers/`: helper tiện ích
- `Middlewares/`: middleware trong HTTP pipeline
- `Responses/`: response format dùng chung
- `Configurations/`: cấu hình database, CORS, OpenAPI
- `Data/`: EF Core DbContext và migration sau này
- `Modules/`: nơi đặt các module nghiệp vụ
- `Modules/Users/`: module user mẫu
- `Controllers/`: nhận HTTP request và trả response
- `DTOs/`: request object và update object
- `Models/`: database/domain model
- `Repositories/`: truy xuất database
- `Services/`: xử lý business logic
- `Properties/`: cấu hình launch profile
- `Program.cs`: entry khởi động ASP.NET Core app

## 6. Luồng chạy hiện tại của app

Luồng cơ bản:

1. `Program.cs` khởi động ASP.NET Core.
2. App đăng ký controllers, database, CORS, OpenAPI và các module.
3. `AddUsersModule()` đăng ký `IUserRepository`, `UserRepository`, `IUserService` và `UserService`.
4. Request đi vào `UsersController`.
5. Controller nhận request và gọi `IUserService`.
6. Service xử lý business logic.
7. Service gọi `IUserRepository` để thao tác dữ liệu.
8. Repository dùng `AppDbContext` để làm việc với EF Core InMemory database.
9. Controller trả JSON response theo format `ApiResponse<T>`.

Tóm tắt:

```text
Program.cs
-> UsersModule
-> UsersController
-> UserService
-> UserRepository
-> AppDbContext
-> User
-> ApiResponse<T>
```

## 7. Cách tạo một module mới theo style của repo này

Mỗi module nên có cấu trúc:

```text
Modules/Products/
├─ Products.md
├─ ProductsModule.cs
├─ Controllers/
│  ├─ Controllers.md
│  └─ ProductsController.cs
├─ DTOs/
│  ├─ DTOs.md
│  ├─ CreateProductDto.cs
│  ├─ UpdateProductDto.cs
│  └─ ProductResponseDto.cs
├─ Models/
│  ├─ Models.md
│  └─ Product.cs
├─ Repositories/
│  ├─ Repositories.md
│  ├─ IProductRepository.cs
│  └─ ProductRepository.cs
└─ Services/
   ├─ Services.md
   ├─ IProductService.cs
   └─ ProductService.cs
```

Ý nghĩa từng phần:

- `Controller`: nhận HTTP request, gọi service, trả response
- `Service`: xử lý business logic chính của module
- `Repository`: truy xuất database
- `Model`: đại diện cho dữ liệu/domain/database model
- `DTO`: định nghĩa dữ liệu request/response
- `Module`: đăng ký dependency injection cho module
- `*.md`: tài liệu mô tả folder/module bằng English và tiếng Việt

Có thể copy folder:

```text
Modules/Users
```

Sau đó đổi tên class và endpoint theo module thật.

Ví dụ:

```text
UsersController.cs
-> ProductsController.cs
```

## 8. Quy tắc đặt tên đang dùng

### Namespace/folder

Repo hiện tại đang dùng namespace dạng:

```text
server.Modules.Users
```

Nếu tên module có nhiều từ, nên dùng PascalCase rõ nghĩa:

```text
UserProfiles
OrderItems
```

Trong C#, namespace và folder thường dùng PascalCase.

### Class trong module

Dùng PascalCase theo feature:

```text
UsersController.cs
UserService.cs
UserRepository.cs
User.cs
UsersModule.cs
```

Ví dụ module products:

```text
ProductsController.cs
ProductService.cs
ProductRepository.cs
Product.cs
ProductsModule.cs
```

### Interface

Interface bắt đầu bằng chữ `I`:

```text
IUserService.cs
IUserRepository.cs
IProductService.cs
IProductRepository.cs
```

### DTO

Dùng format:

```text
CreateModuleDto.cs
UpdateModuleDto.cs
ModuleResponseDto.cs
```

Ví dụ:

```text
CreateProductDto.cs
UpdateProductDto.cs
ProductResponseDto.cs
```

### Endpoint

Endpoint nên dùng plural noun:

```text
/api/users
/api/products
/api/orders
```

## 9. Validation trong repo này

Repo đã dùng validation annotation mặc định của .NET:

```csharp
[Required]
[StringLength(150, MinimumLength = 2)]
public string FullName { get; set; } = string.Empty;

[Required]
[EmailAddress]
[StringLength(255)]
public string Email { get; set; } = string.Empty;
```

Controller dùng:

```csharp
[ApiController]
[ValidateModel]
public sealed class UsersController : ControllerBase
```

Mục tiêu:

- không validate thủ công trong controller
- giữ request rule trong DTO
- giảm lỗi dữ liệu vào service
- trả response validation thống nhất
- dễ đọc và dễ test

## 10. Database trong repo này

Repo hiện dùng EF Core InMemory cho dev/test nhanh:

```csharp
options.UseInMemoryDatabase("ServerDb")
```

Config nằm ở:

```text
Configurations/Database/DatabaseConfiguration.cs
```

`AppDbContext` nằm ở:

```text
Data/AppDbContext.cs
```

Khi muốn dùng SQL Server thật, có thể cài package:

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

Sau đó đổi cấu hình database:

```csharp
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
```

Ví dụ connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ServerDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Trong production, nên dùng migration thay vì chỉ dựa vào database tự sinh.

## 11. Error handling trong repo này

Repo hiện đã có global exception middleware:

```text
Common/Middlewares/GlobalExceptionMiddleware.cs
```

Hiện middleware xử lý:

- `NotFoundException` -> HTTP 404
- Exception khác -> HTTP 500

Mục tiêu:

- response lỗi thống nhất
- map lỗi nghiệp vụ sang HTTP status phù hợp
- không để controller xử lý lỗi lặp lại
- không leak stack trace ở production

Gợi ý class sau này:

```text
BadRequestException.cs
ConflictException.cs
UnauthorizedException.cs
ForbiddenException.cs
ValidationException.cs
```

## 12. Auth và Security trong repo này

Folder `Auth` hiện là placeholder:

```text
Modules/Auth/
```

Khi cần auth, có thể thêm:

- ASP.NET Core Authentication
- JWT Bearer authentication
- role/permission
- password hashing
- refresh token
- current user service

Ví dụ dependency sau này:

```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

Không nên thêm security quá sớm nếu app đang ở giai đoạn học cấu trúc controller/service/repository.

## 13. Swagger/OpenAPI

Repo hiện đã có OpenAPI document built-in qua:

```text
Microsoft.AspNetCore.OpenApi
```

Khi chạy development, OpenAPI ở:

```text
http://localhost:5217/openapi/v1.json
```

Nếu muốn có Swagger UI đẹp để bấm thử API trên browser, có thể thêm Swashbuckle:

```bash
dotnet add package Swashbuckle.AspNetCore
```

Sau đó cấu hình thêm trong `Configurations/Swagger/SwaggerConfiguration.cs`.

## 14. CORS và cấu hình app

CORS đang được cấu hình trong:

```text
Configurations/Cors/CorsConfiguration.cs
```

Allowed origins đang nằm trong:

```text
appsettings.json
appsettings.Development.json
```

Ví dụ:

```json
{
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:3000",
      "http://localhost:5173",
      "http://localhost:4200"
    ]
  }
}
```

Có thể thêm origin frontend của bạn vào danh sách này khi cần.

## 15. Quy tắc tổ chức code nên giữ

- Controller chỉ nhận request, gọi service và trả response
- Service chứa business logic
- Repository chỉ lo truy xuất database
- Model đại diện cho domain/database model
- DTO đại diện dữ liệu đi vào và đi ra API
- Config nên nằm trong `Configurations`
- Exception handling nên nằm trong `Common/Exceptions` và `Common/Middlewares`
- Response format dùng chung nên nằm trong `Common/Responses`
- Helper dùng chung nên nằm trong `Common/Helpers`
- Không nhồi business logic vào `Program.cs`
- Không để controller gọi trực tiếp quá nhiều query phức tạp
- Không để model lộ trực tiếp ra API response nếu app bắt đầu lớn
- Mỗi module nên có file `ModuleNameModule.cs` để đăng ký dependency riêng

## 16. Cách scale project khi API lớn hơn

Khi app tăng độ phức tạp, có thể mở rộng thêm:

- `Auth/`
- `Roles/`
- `Permissions/`
- `Products/`
- `Orders/`
- `Files/`
- `Emails/`
- `Jobs/`
- `Cache/`
- `Notifications/`
- `Payments/`

Ví dụ:

```text
Modules/
├─ Auth/
├─ Users/
├─ Products/
├─ Orders/
├─ Payments/
└─ Notifications/
```

Nếu team đi theo feature-based architecture, có thể giữ controller, service, repository, model và DTO trong từng module như template hiện tại.

## 17. Khi nào nên tách repository hoặc mapper rõ hơn?

Repository nên giữ riêng khi:

- service bắt đầu có nhiều query database
- nhiều service cùng cần truy xuất một model/entity
- muốn test business logic dễ hơn
- muốn controller/service không phụ thuộc chi tiết database
- muốn đổi query hoặc database ít ảnh hưởng tầng API

Mapper nên thêm riêng khi:

- response không giống model
- cần ẩn field nhạy cảm
- cần format dữ liệu trước khi trả cho client
- nhiều endpoint dùng cùng cách chuyển đổi

Ví dụ có thể thêm:

```text
Modules/Users/Mappers/
├─ Mappers.md
└─ UserMapper.cs
```

Không cần tạo quá nhiều abstraction nếu module vẫn rất nhỏ, nhưng với ASP.NET Core thì controller/service/repository là cấu trúc quen thuộc và dễ mở rộng.

## 18. Chạy project trong Visual Studio

Mở project:

1. `File` -> `Open` -> `Project/Solution`
2. Chọn `server.csproj`
3. Đợi restore dependency
4. Chọn profile `http`
5. Bấm Run

Chạy test request:

```text
Mở server.http -> bấm Send Request
```

Dừng server:

```text
Debug toolbar -> Stop
```

## 19. Chạy project trong VS Code

Mở folder:

```bash
code .
```

Restore và build:

```bash
dotnet restore
dotnet build
```

Chạy app:

```bash
dotnet run --launch-profile http
```

Dừng server:

```text
Ctrl + C trong terminal
```

Nếu port bị chiếm:

```powershell
netstat -ano | Select-String ':5217'
Stop-Process -Id <PID>
```

Thay `<PID>` bằng số ở cột cuối.

## 20. Checklist khi tạo API project mới

- clone repo
- mở bằng Visual Studio, Rider hoặc VS Code
- kiểm tra .NET SDK 10
- chạy `dotnet restore`
- chạy `dotnet build`
- chạy `dotnet run --launch-profile http`
- kiểm tra `appsettings.json`
- tạo module mới từ module `Users`
- viết DTO trước khi viết controller
- giữ business logic trong service
- tách mapper khi response khác model
- thêm exception riêng khi có nhiều lỗi nghiệp vụ
- chuyển sang SQL Server/PostgreSQL khi cần database thật
- thêm Swagger UI khi API bắt đầu nhiều endpoint
- chạy `dotnet build` trước khi commit

## 21. Gợi ý hướng phát triển tiếp cho template này

Nếu muốn biến template này thành base mạnh hơn, có thể thêm:

- Swagger UI bằng Swashbuckle
- global exception middleware chi tiết hơn
- response format thống nhất cho validation mặc định
- JWT auth flow
- role/permission
- SQL Server hoặc PostgreSQL config thật
- EF Core migrations
- Dockerfile
- Docker Compose cho database
- request logging
- pagination helper
- base model có `CreatedAt`, `UpdatedAt`
- mapper layer riêng
- unit test cho service
- integration test cho controller
- CI check build/test

## 22. Tóm tắt

Nếu bạn muốn một setup backend cân bằng giữa:

- dễ bắt đầu
- dễ đọc
- cấu trúc rõ
- quen thuộc với C# backend
- dễ test
- dễ mở rộng database/auth/swagger sau này
- phù hợp học ASP.NET Core bài bản

thì `C# + ASP.NET Core Web API + EF Core` là lựa chọn rất thực dụng.

Template này đang đi theo hướng đó:

- entry rõ
- module users mẫu rõ
- controller/service/repository/model tách riêng
- DTO riêng
- EF Core InMemory chạy nhanh cho dev/test
- CORS và OpenAPI đã có sẵn
- folder có tài liệu song ngữ
- dễ copy module để phát triển tiếp

---
