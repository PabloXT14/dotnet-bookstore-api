using DotnetBookstoreApi.Api.Services.Books;

namespace DotnetBookstoreApi.Api.Services;

public static class DependencyInjectionExtension
{
    public static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IBookService, BookService>();
    }
}