using System.Collections.ObjectModel;
using System.Threading;
using GraphQL.Api.Domain.Entities;

namespace GraphQL.Api.Infrastructure.Data;

public sealed class FakeDbContext
{
    private readonly ReaderWriterLockSlim _lock = new(LockRecursionPolicy.SupportsRecursion);
    private readonly List<Author> _authors;
    private readonly List<Book> _books;
    private readonly List<Review> _reviews;

    public FakeDbContext()
    {
        var seed = FakeDataSeeder.Create();
        _authors = seed.Authors.Select(EntityCloner.Clone).ToList();
        _books = seed.Books.Select(EntityCloner.Clone).ToList();
        _reviews = seed.Reviews.Select(EntityCloner.Clone).ToList();
        SyncBookReviews();
    }

    public Task<TResult> ReadAsync<TResult>(Func<IReadOnlyList<Author>, IReadOnlyList<Book>, IReadOnlyList<Review>, TResult> readOperation)
    {
        _lock.EnterReadLock();
        try
        {
            var authors = new ReadOnlyCollection<Author>(_authors.Select(EntityCloner.Clone).ToList());
            var books = new ReadOnlyCollection<Book>(_books.Select(EntityCloner.Clone).ToList());
            var reviews = new ReadOnlyCollection<Review>(_reviews.Select(EntityCloner.Clone).ToList());
            return Task.FromResult(readOperation(authors, books, reviews));
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    public Task<TResult> WriteAsync<TResult>(Func<List<Author>, List<Book>, List<Review>, TResult> writeOperation)
    {
        _lock.EnterWriteLock();
        try
        {
            var result = writeOperation(_authors, _books, _reviews);
            SyncBookReviews();
            return Task.FromResult(result);
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    private void SyncBookReviews()
    {
        foreach (var book in _books)
        {
            var reviews = _reviews.Where(r => r.BookId == book.Id).Select(EntityCloner.Clone).ToList();
            book.Reviews = reviews;
        }
    }
}
