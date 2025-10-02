using GraphQL.Api.Domain.Enums;

namespace GraphQL.Api.Domain.Entities;

public sealed class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid AuthorId { get; set; }
    public decimal Price { get; set; }
    public Genre Genre { get; set; }
    public DateTime PublishedOn { get; set; }
    public IReadOnlyCollection<Review> Reviews { get; set; } = Array.Empty<Review>();
}
