using GraphQL.Api.Application.Interfaces;
using GraphQL.Api.Domain.Entities;
using GreenDonut;

namespace GraphQL.Api.GraphQL.DataLoaders;

public sealed class AuthorByIdDataLoader(IBatchScheduler batchScheduler, IAuthorService authorService) : BatchDataLoader<Guid, Author>(batchScheduler)
{
    private readonly IAuthorService _authorService = authorService;

    protected override async Task<IReadOnlyDictionary<Guid, Author>> LoadBatchAsync(IReadOnlyList<Guid> keys, CancellationToken cancellationToken)
    {
        var keyLookup = keys.ToHashSet();
        var authors = await _authorService.GetAuthorsAsync(cancellationToken);
        return authors
            .Where(author => keyLookup.Contains(author.Id))
            .ToDictionary(author => author.Id);
    }
}
