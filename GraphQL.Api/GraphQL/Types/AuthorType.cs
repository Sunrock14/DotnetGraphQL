using GraphQL.Api.Domain.Entities;
using GraphQL.Api.Domain.Enums;
using HotChocolate.Types;

namespace GraphQL.Api.GraphQL.Types;

public sealed class AuthorType : ObjectType<Author>
{
    protected override void Configure(IObjectTypeDescriptor<Author> descriptor)
    {
        descriptor.Description("Represents an author contributing to the catalog.");

        descriptor.Field(author => author.Id)
            .Type<NonNullType<UuidType>>();

        descriptor.Field(author => author.FirstName)
            .Type<NonNullType<StringType>>();

        descriptor.Field(author => author.LastName)
            .Type<NonNullType<StringType>>();

        descriptor.Field(author => author.FullName)
            .Type<NonNullType<StringType>>()
            .Description("Full name convenience field.");

        descriptor.Field(author => author.Country)
            .Type<NonNullType<StringType>>();

        descriptor.Field(author => author.DateOfBirth)
            .Type<NonNullType<DateType>>();

        descriptor.Field(author => author.PrimaryGenres)
            .Type<NonNullType<ListType<NonNullType<EnumType<Genre>>>>>();
    }
}
