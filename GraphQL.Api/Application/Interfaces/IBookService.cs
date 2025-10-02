using GraphQL.Api.Domain.Entities;
using GraphQL.Api.Domain.Enums;
using GraphQL.Api.Application.Models;

namespace GraphQL.Api.Application.Interfaces;

public interface IBookService
{
    Task<IReadOnlyCollection<Book>> GetBooksAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Book>> GetBooksByGenreAsync(Genre genre, CancellationToken cancellationToken = default);
    Task<Book?> GetBookAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Book> CreateBookAsync(BookCreateModel model, CancellationToken cancellationToken = default);
    Task<Book?> UpdateBookPriceAsync(Guid id, decimal price, CancellationToken cancellationToken = default);
}
