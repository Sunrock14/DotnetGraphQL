using GraphQL.Api.Application.Interfaces;
using GraphQL.Api.Domain.Entities;

namespace GraphQL.Api.Application.Services;

public sealed class AuthorService(IAuthorRepository repository) : IAuthorService
{
    private readonly IAuthorRepository _repository = repository;

    public Task<IReadOnlyCollection<Author>> GetAuthorsAsync(CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(cancellationToken);

    public Task<Author?> GetAuthorAsync(Guid id, CancellationToken cancellationToken = default)
        => _repository.GetByIdAsync(id, cancellationToken);
}
