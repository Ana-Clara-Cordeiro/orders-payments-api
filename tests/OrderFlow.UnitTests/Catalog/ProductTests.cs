using OrderFlow.Domain.Catalog;
using OrderFlow.Domain.Common;

namespace OrderFlow.UnitTests.Catalog;

public class ProductTests
{
    private static readonly Guid CategoryId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_SetsAllFields()
    {
        var product = Product.Create("COLA-350", "Cola can", "350 ml can", 5.99m, CategoryId, 10);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("COLA-350", product.Sku);
        Assert.Equal("Cola can", product.Name);
        Assert.Equal("350 ml can", product.Description);
        Assert.Equal(5.99m, product.Price);
        Assert.Equal(CategoryId, product.CategoryId);
        Assert.Equal(10, product.StockQuantity);
        Assert.True(product.IsActive);
    }

    [Fact]
    public void Create_WithLowerCaseSku_StoresUpperCase()
    {
        var product = Product.Create("cola-350", "Cola can", null, 5.99m, CategoryId, 10);

        Assert.Equal("COLA-350", product.Sku);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyName_Throws(string name)
    {
        Assert.Throws<DomainException>(() =>
            Product.Create("COLA-350", name, null, 5.99m, CategoryId, 10));
    }

    [Fact]
    public void Create_WithNameTooLong_Throws()
    {
        var name = new string('a', 121);

        Assert.Throws<DomainException>(() =>
            Product.Create("COLA-350", name, null, 5.99m, CategoryId, 10));
    }

    [Fact]
    public void Create_WithZeroPrice_Throws()
    {
        Assert.Throws<DomainException>(() =>
            Product.Create("COLA-350", "Cola can", null, 0m, CategoryId, 10));
    }

    [Fact]
    public void Create_WithNegativePrice_Throws()
    {
        Assert.Throws<DomainException>(() =>
            Product.Create("COLA-350", "Cola can", null, -1m, CategoryId, 10));
    }

    [Fact]
    public void Create_WithThreeDecimalPlaces_Throws()
    {
        Assert.Throws<DomainException>(() =>
            Product.Create("COLA-350", "Cola can", null, 9.999m, CategoryId, 10));
    }

    [Fact]
    public void Create_WithNegativeStock_Throws()
    {
        Assert.Throws<DomainException>(() =>
            Product.Create("COLA-350", "Cola can", null, 5.99m, CategoryId, -1));
    }

    [Fact]
    public void Create_WithEmptyCategory_Throws()
    {
        Assert.Throws<DomainException>(() =>
            Product.Create("COLA-350", "Cola can", null, 5.99m, Guid.Empty, 10));
    }

    [Fact]
    public void RemoveStock_WithEnoughStock_DecreasesQuantity()
    {
        var product = Product.Create("COLA-350", "Cola can", null, 5.99m, CategoryId, 10);

        product.RemoveStock(3);

        Assert.Equal(7, product.StockQuantity);
    }

    [Fact]
    public void RemoveStock_MoreThanAvailable_Throws()
    {
        var product = Product.Create("COLA-350", "Cola can", null, 5.99m, CategoryId, 10);

        Assert.Throws<DomainException>(() => product.RemoveStock(11));
    }

    [Fact]
    public void AddStock_WithZero_Throws()
    {
        var product = Product.Create("COLA-350", "Cola can", null, 5.99m, CategoryId, 10);

        Assert.Throws<DomainException>(() => product.AddStock(0));
    }

    [Fact]
    public void Deactivate_SetsIsActiveFalse()
    {
        var product = Product.Create("COLA-350", "Cola can", null, 5.99m, CategoryId, 10);

        product.Deactivate();

        Assert.False(product.IsActive);
    }
}
