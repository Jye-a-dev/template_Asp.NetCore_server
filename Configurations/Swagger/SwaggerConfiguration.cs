namespace server.Configurations.Swagger;

public static class SwaggerConfiguration
{
    public static IServiceCollection AddSwaggerDocs(this IServiceCollection services)
    {
        services.AddOpenApi();
        return services;
    }

    public static WebApplication UseSwaggerDocs(this WebApplication app)
    {
        app.MapOpenApi();
        return app;
    }
}
