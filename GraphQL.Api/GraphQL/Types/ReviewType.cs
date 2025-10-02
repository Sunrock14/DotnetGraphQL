using GraphQL.Api.Domain.Entities;
using HotChocolate.Types;

namespace GraphQL.Api.GraphQL.Types;

public sealed class ReviewType : ObjectType<Review>
{
    protected override void Configure(IObjectTypeDescriptor<Review> descriptor)
    {
        descriptor.Description("Represents a critical review left for a book.");

        descriptor.Field(review => review.Id)
            .Type<NonNullType<UuidType>>();

        descriptor.Field(review => review.BookId)
            .Type<NonNullType<UuidType>>();

        descriptor.Field(review => review.ReviewerName)
            .Type<NonNullType<StringType>>();

        descriptor.Field(review => review.Rating)
            .Type<NonNullType<IntType>>();

        descriptor.Field(review => review.Comment)
            .Type<NonNullType<StringType>>();

        descriptor.Field(review => review.CreatedOn)
            .Type<NonNullType<DateTimeType>>();
    }
}
