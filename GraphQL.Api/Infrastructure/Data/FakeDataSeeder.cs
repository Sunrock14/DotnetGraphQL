using GraphQL.Api.Domain.Entities;
using GraphQL.Api.Domain.Enums;

namespace GraphQL.Api.Infrastructure.Data;

internal static class FakeDataSeeder
{
    public static FakeDatabaseSeed Create()
    {
        var authors = new[]
        {
            new Author
            {
                Id = Guid.Parse("1a058b15-4f9b-4fe4-a2f1-3b6a780d5eaa"),
                FirstName = "Ursula",
                LastName = "Le Guin",
                Country = "USA",
                DateOfBirth = new DateTime(1929, 10, 21),
                PrimaryGenres = new[] { Genre.Fantasy, Genre.ScienceFiction }
            },
            new Author
            {
                Id = Guid.Parse("c4b458fa-780b-4fc4-88ba-d0a053cf01ee"),
                FirstName = "Haruki",
                LastName = "Murakami",
                Country = "Japan",
                DateOfBirth = new DateTime(1949, 1, 12),
                PrimaryGenres = new[] { Genre.Mystery, Genre.Fantasy }
            },
            new Author
            {
                Id = Guid.Parse("af6e2d81-7f6c-4f14-a260-e6ed20570e61"),
                FirstName = "Margaret",
                LastName = "Atwood",
                Country = "Canada",
                DateOfBirth = new DateTime(1939, 11, 18),
                PrimaryGenres = new[] { Genre.ScienceFiction, Genre.History }
            }
        };

        var books = new[]
        {
            new Book
            {
                Id = Guid.Parse("2aabcf9e-3b7c-49fd-9df9-9f4b34685b05"),
                Title = "The Left Hand of Darkness",
                Isbn = "978-0-441-47812-5",
                Description = "A landmark work of science fiction exploring gender and society on the planet Gethen.",
                AuthorId = authors[0].Id,
                Price = 16.50m,
                Genre = Genre.ScienceFiction,
                PublishedOn = new DateTime(1969, 3, 1)
            },
            new Book
            {
                Id = Guid.Parse("5181c112-772b-47e1-8ad0-2732b6a1e510"),
                Title = "Kafka on the Shore",
                Isbn = "978-1-4000-7931-8",
                Description = "A surreal coming-of-age story interlacing two characters navigating metaphysical mysteries.",
                AuthorId = authors[1].Id,
                Price = 18.99m,
                Genre = Genre.Fantasy,
                PublishedOn = new DateTime(2002, 9, 12)
            },
            new Book
            {
                Id = Guid.Parse("8b4b5e86-0b7d-446e-8f86-63febd82d49c"),
                Title = "The Handmaid's Tale",
                Isbn = "978-0-385-49081-8",
                Description = "A dystopian novel examining themes of power, gender, and autonomy in Gilead.",
                AuthorId = authors[2].Id,
                Price = 15.75m,
                Genre = Genre.ScienceFiction,
                PublishedOn = new DateTime(1985, 3, 17)
            }
        };

        var reviews = new[]
        {
            new Review
            {
                Id = Guid.Parse("c5e33b76-92bd-4dd1-93c0-a28ff0234b83"),
                BookId = books[0].Id,
                ReviewerName = "Literary Review",
                Rating = 5,
                Comment = "An unforgettable meditation on otherness and humanity.",
                CreatedOn = new DateTime(2018, 6, 1)
            },
            new Review
            {
                Id = Guid.Parse("5de84b37-86c0-4e3d-83f6-2227af5a02b6"),
                BookId = books[1].Id,
                ReviewerName = "Tokyo Times",
                Rating = 4,
                Comment = "Murakami's dreamlike narrative is both hypnotic and heartfelt.",
                CreatedOn = new DateTime(2020, 1, 24)
            },
            new Review
            {
                Id = Guid.Parse("7f1e4d7d-3cd6-4985-9d7b-53d76ae2f694"),
                BookId = books[2].Id,
                ReviewerName = "The Guardian",
                Rating = 5,
                Comment = "A chillingly prescient tale that remains fiercely relevant.",
                CreatedOn = new DateTime(2019, 9, 9)
            }
        };

        return new FakeDatabaseSeed
        {
            Authors = authors,
            Books = books,
            Reviews = reviews
        };
    }
}
