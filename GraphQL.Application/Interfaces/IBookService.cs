using GraphQL.Domain.Dtos;
using GraphQL.Domain.Entities;
using GraphQL.Domain.Enums;

namespace GraphQL.Application.Interfaces;

public interface IBookService
{
    Task<IReadOnlyCollection<Book>> GetBooksAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Book>> GetBooksByGenreAsync(Genre genre, CancellationToken cancellationToken = default);
    Task<Book?> GetBookAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Book> CreateBookAsync(BookCreateModel model, CancellationToken cancellationToken = default);
    Task<Book?> UpdateBookPriceAsync(Guid id, decimal price, CancellationToken cancellationToken = default);
}
