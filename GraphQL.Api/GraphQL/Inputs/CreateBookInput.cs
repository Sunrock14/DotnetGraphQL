using GraphQL.Api.Domain.Enums;
using HotChocolate.Types.Relay;

namespace GraphQL.Api.GraphQL.Inputs;

public sealed class CreateBookInput
{
    [ID]
    public Guid AuthorId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Isbn { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public Genre Genre { get; init; }
    public DateTime PublishedOn { get; init; }
}
