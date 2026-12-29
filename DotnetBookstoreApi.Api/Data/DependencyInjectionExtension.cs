using Microsoft.EntityFrameworkCore;

namespace DotnetBookstoreApi.Api.Data;

public static class DependencyInjectionExtension
{
    public static void AddData(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection"))
        );
    }
}