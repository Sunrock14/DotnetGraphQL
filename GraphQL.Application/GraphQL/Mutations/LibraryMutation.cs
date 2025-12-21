using GraphQL.Application.Interfaces;
using GraphQL.Application.GraphQL.Inputs;
using GraphQL.Domain.Dtos;
using GraphQL.Domain.Entities;

namespace GraphQL.Application.GraphQL.Mutations;

public sealed class LibraryMutation
{
    public async Task<Book> CreateBookAsync(
        CreateBookInput input,
        [Service] IBookService bookService,
        CancellationToken cancellationToken)
    {
        var model = new BookCreateModel
        {
            AuthorId = input.AuthorId,
            Title = input.Title,
            Description = input.Description,
            Isbn = input.Isbn,
            Price = input.Price,
            Genre = input.Genre,
            PublishedOn = input.PublishedOn
        };

        return await bookService.CreateBookAsync(model, cancellationToken);
    }

    public async Task<Book?> UpdateBookPriceAsync(
        UpdateBookPriceInput input,
        [Service] IBookService bookService,
        CancellationToken cancellationToken)
    {
        return await bookService.UpdateBookPriceAsync(input.BookId, input.Price, cancellationToken);
    }
}
