using GraphQL.Api.Domain.Entities;

namespace GraphQL.Api.Application.Interfaces;

public interface IAuthorService
{
    Task<IReadOnlyCollection<Author>> GetAuthorsAsync(CancellationToken cancellationToken = default);
    Task<Author?> GetAuthorAsync(Guid id, CancellationToken cancellationToken = default);
}
