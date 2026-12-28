using OrderFlow.Application.Abstractions;
using OrderFlow.Application.Common;
using OrderFlow.Domain.Catalog;

namespace OrderFlow.Application.Catalog.Categories;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryResponse>> ListAsync(CancellationToken ct);

    Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken ct);
}

internal sealed class CategoryService(ICategoryRepository categories, IUnitOfWork unitOfWork) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryResponse>> ListAsync(CancellationToken ct)
    {
        var list = await categories.ListAsync(ct);
        return [.. list.Select(ToResponse)];
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken ct)
    {
        // Same trimming the entity applies, so " Drinks " is found as a duplicate of "Drinks".
        var name = request.Name?.Trim() ?? string.Empty;

        if (await categories.NameExistsAsync(name, ct))
        {
            throw new ConflictException($"A category named '{name}' already exists.");
        }

        var category = Category.Create(name, request.Description);
        categories.Add(category);
        await unitOfWork.SaveChangesAsync(ct);

        return ToResponse(category);
    }

    private static CategoryResponse ToResponse(Category category) =>
        new(category.Id, category.Name, category.Description, category.CreatedAt);
}
