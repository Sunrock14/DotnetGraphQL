using GraphQL.Api.Domain.Entities;

namespace GraphQL.Api.Infrastructure.Data;

internal static class EntityCloner
{
    public static Author Clone(Author source) => new()
    {
        Id = source.Id,
        FirstName = source.FirstName,
        LastName = source.LastName,
        Country = source.Country,
        DateOfBirth = source.DateOfBirth,
        PrimaryGenres = source.PrimaryGenres.ToArray()
    };

    public static Book Clone(Book source) => new()
    {
        Id = source.Id,
        Title = source.Title,
        Description = source.Description,
        Isbn = source.Isbn,
        AuthorId = source.AuthorId,
        Price = source.Price,
        Genre = source.Genre,
        PublishedOn = source.PublishedOn,
        Reviews = source.Reviews.Select(Clone).ToList()
    };

    public static Review Clone(Review source) => new()
    {
        Id = source.Id,
        BookId = source.BookId,
        ReviewerName = source.ReviewerName,
        Rating = source.Rating,
        Comment = source.Comment,
        CreatedOn = source.CreatedOn
    };
}
