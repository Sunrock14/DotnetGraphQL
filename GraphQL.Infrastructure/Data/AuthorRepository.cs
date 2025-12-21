using GraphQL.Application.Interfaces;
using GraphQL.Domain.Entities;

namespace GraphQL.Infrastructure.Data;

internal sealed class AuthorRepository(FakeDbContext context) : IAuthorRepository
{
    private readonly FakeDbContext _context = context;

    public Task<IReadOnlyCollection<Author>> GetAllAsync(CancellationToken cancellationToken = default)
        => _context.ReadAsync((authors, _, _) => (IReadOnlyCollection<Author>)authors.ToList());

    public Task<Author?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.ReadAsync((authors, _, _) => authors.FirstOrDefault(author => author.Id == id));
}
