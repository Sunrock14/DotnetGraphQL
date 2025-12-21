using GraphQL.Domain.Enums;

namespace GraphQL.Domain.Dtos;

public sealed class BookCreateModel
{
    public string Title { get; init; } = string.Empty;
    public string Isbn { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Guid AuthorId { get; init; }
    public decimal Price { get; init; }
    public Genre Genre { get; init; }
    public DateTime PublishedOn { get; init; }
}
