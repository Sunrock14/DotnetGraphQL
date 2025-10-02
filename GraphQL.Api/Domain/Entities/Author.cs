using GraphQL.Api.Domain.Enums;

namespace GraphQL.Api.Domain.Entities;

public sealed class Author
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public DateTime DateOfBirth { get; init; }
    public string Country { get; init; } = string.Empty;
    public IReadOnlyCollection<Genre> PrimaryGenres { get; init; } = Array.Empty<Genre>();

    public string FullName => $"{FirstName} {LastName}".Trim();
}
