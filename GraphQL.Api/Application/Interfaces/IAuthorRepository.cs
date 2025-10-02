using GraphQL.Api.Domain.Entities;

namespace GraphQL.Api.Application.Interfaces;

public interface IAuthorRepository
{
    Task<IReadOnlyCollection<Author>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Author?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
