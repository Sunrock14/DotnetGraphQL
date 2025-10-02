using GraphQL.Api.Application.Interfaces;
using GraphQL.Api.Application.Models;
using GraphQL.Api.Domain.Entities;
using GraphQL.Api.Domain.Enums;

namespace GraphQL.Api.Application.Services;

public sealed class BookService(IBookRepository repository, IAuthorRepository authorRepository) : IBookService
{
    private readonly IBookRepository _repository = repository;
    private readonly IAuthorRepository _authorRepository = authorRepository;

    public Task<IReadOnlyCollection<Book>> GetBooksAsync(CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(cancellationToken);

    public Task<IReadOnlyCollection<Book>> GetBooksByGenreAsync(Genre genre, CancellationToken cancellationToken = default)
        => _repository.GetByGenreAsync(genre, cancellationToken);

    public Task<Book?> GetBookAsync(Guid id, CancellationToken cancellationToken = default)
        => _repository.GetByIdAsync(id, cancellationToken);

    public async Task<Book> CreateBookAsync(BookCreateModel model, CancellationToken cancellationToken = default)
    {
        var author = await _authorRepository.GetByIdAsync(model.AuthorId, cancellationToken);
        if (author is null)
        {
            throw new InvalidOperationException($"Author {model.AuthorId} not found");
        }

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = model.Title,
            Description = model.Description,
            Isbn = model.Isbn,
            AuthorId = model.AuthorId,
            Price = model.Price,
            Genre = model.Genre,
            PublishedOn = model.PublishedOn,
            Reviews = Array.Empty<Review>()
        };

        return await _repository.AddAsync(book, cancellationToken);
    }

    public Task<Book?> UpdateBookPriceAsync(Guid id, decimal price, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(id, book =>
        {
            if (price <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price), "Price must be positive");
            }

            book.Price = price;
        }, cancellationToken);
}
