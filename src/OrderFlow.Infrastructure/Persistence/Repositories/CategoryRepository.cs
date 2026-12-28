using Microsoft.EntityFrameworkCore;

using OrderFlow.Application.Abstractions;
using OrderFlow.Domain.Catalog;

namespace OrderFlow.Infrastructure.Persistence.Repositories;

internal sealed class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct) =>
        await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> NameExistsAsync(string name, CancellationToken ct) =>
        db.Categories.AnyAsync(c => c.Name == name, ct);

    public void Add(Category category) => db.Categories.Add(category);
}
