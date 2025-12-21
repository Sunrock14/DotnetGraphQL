using GraphQL.Application.Interfaces;
using GraphQL.Application.Services;
using GraphQL.Application.GraphQL.DataLoaders;
using GraphQL.Application.GraphQL.Mutations;
using GraphQL.Application.GraphQL.Queries;
using GraphQL.Application.GraphQL.Types;
using GraphQL.Domain.Enums;
using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GraphQL.Application;

public static class DependencyInjection
{
    public static IRequestExecutorBuilder AddGraphQlServer(this IServiceCollection services)
    {
        return services
            .AddGraphQLServer()
            .AddQueryType<LibraryQuery>()
            .AddMutationType<LibraryMutation>()
            .AddType<BookType>()
            .AddType<AuthorType>()
            .AddType<ReviewType>()
            .AddType(new EnumType<Genre>())
            .AddDataLoader<AuthorByIdDataLoader>()
            .AddFiltering()
            .AddSorting()
            .AddProjections();
    }
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthorService, AuthorService>();
        services.AddScoped<IBookService, BookService>();
        return services;
    }
}
