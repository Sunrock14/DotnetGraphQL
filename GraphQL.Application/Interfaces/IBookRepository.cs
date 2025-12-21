using GraphQL.Domain.Entities;
using GraphQL.Domain.Enums;

namespace GraphQL.Application.Interfaces;

public interface IBookRepository
{
    Task<IReadOnlyCollection<Book>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Book>> GetByGenreAsync(Genre genre, CancellationToken cancellationToken = default);
    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Book> AddAsync(Book book, CancellationToken cancellationToken = default);
    Task<Book?> UpdateAsync(Guid id, Action<Book> updateAction, CancellationToken cancellationToken = default);
}
