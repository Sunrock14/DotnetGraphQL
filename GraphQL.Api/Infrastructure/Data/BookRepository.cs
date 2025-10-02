using GraphQL.Api.Application.Interfaces;
using GraphQL.Api.Domain.Entities;
using GraphQL.Api.Domain.Enums;

namespace GraphQL.Api.Infrastructure.Data;

internal sealed class BookRepository(FakeDbContext context) : IBookRepository
{
    private readonly FakeDbContext _context = context;

    public Task<IReadOnlyCollection<Book>> GetAllAsync(CancellationToken cancellationToken = default)
        => _context.ReadAsync((_, books, _) => (IReadOnlyCollection<Book>)books.ToList());

    public Task<IReadOnlyCollection<Book>> GetByGenreAsync(Genre genre, CancellationToken cancellationToken = default)
        => _context.ReadAsync((_, books, _) => (IReadOnlyCollection<Book>)books.Where(book => book.Genre == genre).ToList());

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.ReadAsync((_, books, _) => books.FirstOrDefault(book => book.Id == id));

    public Task<Book> AddAsync(Book book, CancellationToken cancellationToken = default)
        => _context.WriteAsync((_, books, _) =>
        {
            var copy = EntityCloner.Clone(book);
            books.Add(copy);
            return EntityCloner.Clone(copy);
        });

    public Task<Book?> UpdateAsync(Guid id, Action<Book> updateAction, CancellationToken cancellationToken = default)
        => _context.WriteAsync((_, books, _) =>
        {
            var existing = books.FirstOrDefault(book => book.Id == id);
            if (existing is null)
            {
                return null;
            }

            updateAction(existing);
            return EntityCloner.Clone(existing);
        });
}
