using GraphQL.Api.Domain.Enums;
using GraphQL.Api.GraphQL.DataLoaders;
using GraphQL.Api.GraphQL.Mutations;
using GraphQL.Api.GraphQL.Queries;
using GraphQL.Api.GraphQL.Types;
using HotChocolate.Execution.Configuration;
using HotChocolate.Types;
using Microsoft.Extensions.DependencyInjection;

namespace GraphQL.Api.GraphQL;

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
}
