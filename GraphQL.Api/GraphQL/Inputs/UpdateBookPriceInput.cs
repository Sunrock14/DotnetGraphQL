using HotChocolate.Types.Relay;

namespace GraphQL.Api.GraphQL.Inputs;

public sealed class UpdateBookPriceInput
{
    [ID]
    public Guid BookId { get; init; }
    public decimal Price { get; init; }
}
