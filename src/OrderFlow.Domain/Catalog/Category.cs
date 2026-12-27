using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Catalog;

public sealed class Category : AuditableEntity
{
    public const int NameMaxLength = 80;
    public const int DescriptionMaxLength = 300;

    // Used by EF Core when loading from the database; the rest of the code goes through Create.
    private Category()
    {
        Name = string.Empty;
    }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public static Category Create(string name, string? description)
    {
        var category = new Category();
        category.Update(name, description);
        return category;
    }

    public void Update(string name, string? description)
    {
        Name = ValidateName(name);
        Description = ValidateDescription(description);
    }

    private static string ValidateName(string name)
    {
        var trimmed = name?.Trim();

        if (string.IsNullOrEmpty(trimmed))
        {
            throw new DomainException("Category name is required.");
        }

        if (trimmed.Length > NameMaxLength)
        {
            throw new DomainException($"Category name must have at most {NameMaxLength} characters.");
        }

        return trimmed;
    }

    private static string? ValidateDescription(string? description)
    {
        var trimmed = description?.Trim();

        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        if (trimmed.Length > DescriptionMaxLength)
        {
            throw new DomainException($"Category description must have at most {DescriptionMaxLength} characters.");
        }

        return trimmed;
    }
}
