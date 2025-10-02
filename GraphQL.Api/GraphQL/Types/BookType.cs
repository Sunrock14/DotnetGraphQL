using GraphQL.Api.Domain.Entities;
using GraphQL.Api.Domain.Enums;
using GraphQL.Api.GraphQL.DataLoaders;
using HotChocolate.Types;

namespace GraphQL.Api.GraphQL.Types;

public sealed class BookType : ObjectType<Book>
{
    protected override void Configure(IObjectTypeDescriptor<Book> descriptor)
    {
        descriptor.Description("Represents a book entry in the curated catalog.");

        descriptor.Field(book => book.Id)
            .Type<NonNullType<UuidType>>();

        descriptor.Field(book => book.Title)
            .Type<NonNullType<StringType>>();

        descriptor.Field(book => book.Description)
            .Type<NonNullType<StringType>>();

        descriptor.Field(book => book.Isbn)
            .Type<NonNullType<StringType>>();

        descriptor.Field(book => book.Price)
            .Type<NonNullType<DecimalType>>();

        descriptor.Field(book => book.Genre)
            .Type<NonNullType<EnumType<Genre>>>();

        descriptor.Field(book => book.PublishedOn)
            .Type<NonNullType<DateType>>();

        descriptor.Field(book => book.Reviews)
            .Type<NonNullType<ListType<NonNullType<ReviewType>>>>();

        descriptor.Field("author")
            .Description("The author responsible for the work.")
            .Type<NonNullType<AuthorType>>()
            .ResolveWith<Resolvers>(resolver => resolver.GetAuthorAsync(default!, default!, default));
    }

    private sealed class Resolvers
    {
        public Task<Author> GetAuthorAsync(
            [Parent] Book book,
            AuthorByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
            => dataLoader.LoadAsync(book.AuthorId, cancellationToken);
    }
}
