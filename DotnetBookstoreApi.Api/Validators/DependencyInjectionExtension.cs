using DotnetBookstoreApi.Api.Validators.Book;
using FluentValidation;

namespace DotnetBookstoreApi.Api.Validators;

public static class DependencyInjectionExtension
{
    public static void AddValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateBookValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdateBookValidator>();
    }
}