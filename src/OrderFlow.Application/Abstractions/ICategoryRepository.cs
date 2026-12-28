using OrderFlow.Domain.Catalog;

namespace OrderFlow.Application.Abstractions;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct);
    Task<Category?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<bool> NameExistsAsync(string name, CancellationToken ct);
    void Add(Category category);
}
