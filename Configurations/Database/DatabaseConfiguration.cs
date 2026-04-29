using Microsoft.EntityFrameworkCore;
using server.Common.Constants;
using server.Data;

namespace server.Configurations.Database;

public static class DatabaseConfiguration
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseName = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase(string.IsNullOrWhiteSpace(databaseName)
                ? AppConstants.DatabaseName
                : databaseName));

        return services;
    }
}
