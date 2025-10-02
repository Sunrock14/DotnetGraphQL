using GraphQL.Api.Application.Interfaces;
using GraphQL.Api.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace GraphQL.Api.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<FakeDbContext>();
        services.AddScoped<IAuthorRepository, AuthorRepository>();
        services.AddScoped<IBookRepository, BookRepository>();
        return services;
    }
}
