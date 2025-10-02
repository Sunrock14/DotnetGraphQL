using GraphQL.Api.Application.Interfaces;
using GraphQL.Api.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GraphQL.Api.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthorService, AuthorService>();
        services.AddScoped<IBookService, BookService>();
        return services;
    }
}
