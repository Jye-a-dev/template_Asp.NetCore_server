using server.Common.Middlewares;
using server.Configurations.Cors;
using server.Configurations.Database;
using server.Configurations.Swagger;
using server.Modules.Auth;
using server.Modules.Products;
using server.Modules.Users;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddCorsPolicy(builder.Configuration);
builder.Services.AddSwaggerDocs();

builder.Services.AddUsersModule();
builder.Services.AddAuthModule();
builder.Services.AddProductsModule();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocs();
}

app.UseCorsPolicy();

app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    name = "server",
    status = "running",
    docs = "/openapi/v1.json"
}));

app.Run();
