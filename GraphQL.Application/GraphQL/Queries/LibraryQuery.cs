using GraphQL.Application.Interfaces;
using GraphQL.Domain.Entities;
using GraphQL.Domain.Enums;

namespace GraphQL.Application.GraphQL.Queries;

public sealed class LibraryQuery
{
    [UsePaging(IncludeTotalCount = true, DefaultPageSize = 10)]
    [UseFiltering]
    [UseSorting]
    public async Task<IQueryable<Book>> GetBooksAsync(
        [Service] IBookService bookService,
        CancellationToken cancellationToken)
    {
        var books = await bookService.GetBooksAsync(cancellationToken);
        return books.AsQueryable();
    }

    [UsePaging(IncludeTotalCount = true, DefaultPageSize = 10)]
    [UseFiltering]
    [UseSorting]
    public async Task<IQueryable<Author>> GetAuthorsAsync(
        [Service] IAuthorService authorService,
        CancellationToken cancellationToken)
    {
        var authors = await authorService.GetAuthorsAsync(cancellationToken);
        return authors.AsQueryable();
    }

    public Task<Book?> GetBookByIdAsync(
        Guid id,
        [Service] IBookService bookService,
        CancellationToken cancellationToken)
        => bookService.GetBookAsync(id, cancellationToken);

    public Task<IReadOnlyCollection<Book>> GetBooksByGenreAsync(
        Genre genre,
        [Service] IBookService bookService,
        CancellationToken cancellationToken)
        => bookService.GetBooksByGenreAsync(genre, cancellationToken);

    public Task<Author?> GetAuthorByIdAsync(
        Guid id,
        [Service] IAuthorService authorService,
        CancellationToken cancellationToken)
        => authorService.GetAuthorAsync(id, cancellationToken);
}
