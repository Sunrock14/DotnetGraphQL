namespace GraphQL.Api.Domain.Entities;

public sealed class Review
{
    public Guid Id { get; init; }
    public Guid BookId { get; init; }
    public string ReviewerName { get; init; } = string.Empty;
    public int Rating { get; init; }
    public string Comment { get; init; } = string.Empty;
    public DateTime CreatedOn { get; init; }
}
