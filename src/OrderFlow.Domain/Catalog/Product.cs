using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Catalog;

public sealed class Product : AuditableEntity
{
    public const int SkuMaxLength = 40;
    public const int NameMaxLength = 120;
    public const int DescriptionMaxLength = 1000;
    public const decimal PriceMaxValue = 1_000_000m;

    // Used by EF Core when loading from the database; the rest of the code goes through Create.
    private Product()
    {
        Sku = string.Empty;
        Name = string.Empty;
    }

    public string Sku { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public decimal Price { get; private set; }

    public int StockQuantity { get; private set; }

    public bool IsActive { get; private set; }

    public Guid CategoryId { get; private set; }

    // Navigation property, loaded by EF Core.
    public Category? Category { get; private set; }

    // Concurrency token, filled in by the database. Never set it in code.
    public uint Version { get; private set; }

    public static Product Create(
        string sku,
        string name,
        string? description,
        decimal price,
        Guid categoryId,
        int initialStock)
    {
        if (initialStock < 0)
        {
            throw new DomainException("Product initial stock cannot be negative.");
        }

        var product = new Product
        {
            Sku = ValidateSku(sku),
            StockQuantity = initialStock,
            IsActive = true,
        };

        product.UpdateDetails(name, description, price, categoryId);
        return product;
    }

    public void UpdateDetails(string name, string? description, decimal price, Guid categoryId)
    {
        Name = ValidateName(name);
        Description = ValidateDescription(description);
        Price = ValidatePrice(price);
        CategoryId = ValidateCategoryId(categoryId);
    }

    public void AddStock(int quantity)
    {
        ValidateQuantity(quantity);
        StockQuantity += quantity;
    }

    public void RemoveStock(int quantity)
    {
        ValidateQuantity(quantity);

        if (quantity > StockQuantity)
        {
            throw new DomainException($"Not enough stock for product {Sku}: requested {quantity}, available {StockQuantity}.");
        }

        StockQuantity -= quantity;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private static string ValidateSku(string sku)
    {
        var normalized = sku?.Trim().ToUpperInvariant();

        if (string.IsNullOrEmpty(normalized))
        {
            throw new DomainException("Product SKU is required.");
        }

        if (normalized.Length > SkuMaxLength)
        {
            throw new DomainException($"Product SKU must have at most {SkuMaxLength} characters.");
        }

        return normalized;
    }

    private static string ValidateName(string name)
    {
        var trimmed = name?.Trim();

        if (string.IsNullOrEmpty(trimmed))
        {
            throw new DomainException("Product name is required.");
        }

        if (trimmed.Length > NameMaxLength)
        {
            throw new DomainException($"Product name must have at most {NameMaxLength} characters.");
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
            throw new DomainException($"Product description must have at most {DescriptionMaxLength} characters.");
        }

        return trimmed;
    }

    private static decimal ValidatePrice(decimal price)
    {
        if (price <= 0)
        {
            throw new DomainException("Product price must be greater than zero.");
        }

        if (price > PriceMaxValue)
        {
            throw new DomainException("Product price must be at most 1,000,000.");
        }

        if (decimal.Round(price, 2) != price)
        {
            throw new DomainException("Product price must have at most 2 decimal places.");
        }

        return price;
    }

    private static Guid ValidateCategoryId(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
        {
            throw new DomainException("Product category is required.");
        }

        return categoryId;
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Quantity must be greater than zero.");
        }
    }
}
