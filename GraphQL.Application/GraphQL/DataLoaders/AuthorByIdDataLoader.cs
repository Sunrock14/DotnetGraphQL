using GraphQL.Application.Interfaces;
using GraphQL.Domain.Entities;

namespace GraphQL.Application.GraphQL.DataLoaders;

public sealed class AuthorByIdDataLoader : BatchDataLoader<Guid, Author>
{
    private readonly IAuthorService _authorService;

    public AuthorByIdDataLoader(
        IBatchScheduler batchScheduler,
        IAuthorService authorService,
        DataLoaderOptions? options = null)
        : base(batchScheduler, options)
    {
        _authorService = authorService;
    }

    protected override async Task<IReadOnlyDictionary<Guid, Author>> LoadBatchAsync(IReadOnlyList<Guid> keys, CancellationToken cancellationToken)
    {
        var keyLookup = keys.ToHashSet();
        var authors = await _authorService.GetAuthorsAsync(cancellationToken);
        return authors
            .Where(author => keyLookup.Contains(author.Id))
            .ToDictionary(author => author.Id);
    }
}
