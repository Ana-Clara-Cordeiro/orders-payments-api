namespace OrderFlow.Application.Catalog.Categories;

public sealed record CategoryResponse(Guid Id, string Name, string? Description, DateTimeOffset CreatedAt);

public sealed record CreateCategoryRequest(string Name, string? Description);
