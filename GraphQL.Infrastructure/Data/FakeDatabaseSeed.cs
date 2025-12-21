using GraphQL.Domain.Entities;

namespace GraphQL.Infrastructure.Data;

internal sealed class FakeDatabaseSeed
{
    public required IEnumerable<Author> Authors { get; init; }
    public required IEnumerable<Book> Books { get; init; }
    public required IEnumerable<Review> Reviews { get; init; }
}
