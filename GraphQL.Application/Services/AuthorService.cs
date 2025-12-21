using GraphQL.Application.Interfaces;
using GraphQL.Domain.Entities;

namespace GraphQL.Application.Services;

public sealed class AuthorService(IAuthorRepository repository) : IAuthorService
{
    private readonly IAuthorRepository _repository = repository;

    public Task<IReadOnlyCollection<Author>> GetAuthorsAsync(CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(cancellationToken);

    public Task<Author?> GetAuthorAsync(Guid id, CancellationToken cancellationToken = default)
        => _repository.GetByIdAsync(id, cancellationToken);
}
