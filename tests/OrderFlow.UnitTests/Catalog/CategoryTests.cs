using OrderFlow.Domain.Catalog;
using OrderFlow.Domain.Common;

namespace OrderFlow.UnitTests.Catalog;

public class CategoryTests
{
    [Fact]
    public void Create_WithValidData_SetsAllFields()
    {
        var category = Category.Create("Drinks", "Sodas, juices and water");

        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal("Drinks", category.Name);
        Assert.Equal("Sodas, juices and water", category.Description);
    }

    [Fact]
    public void Create_WithSpacesAroundName_TrimsName()
    {
        var category = Category.Create("  Drinks  ", null);

        Assert.Equal("Drinks", category.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyName_Throws(string name)
    {
        Assert.Throws<DomainException>(() => Category.Create(name, null));
    }

    [Fact]
    public void Create_WithNameTooLong_Throws()
    {
        var name = new string('a', 81);

        Assert.Throws<DomainException>(() => Category.Create(name, null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankDescription_StoresNull(string description)
    {
        var category = Category.Create("Drinks", description);

        Assert.Null(category.Description);
    }

    [Fact]
    public void Create_WithDescriptionTooLong_Throws()
    {
        var description = new string('a', 301);

        Assert.Throws<DomainException>(() => Category.Create("Drinks", description));
    }

    [Fact]
    public void Update_WithValidData_ChangesFields()
    {
        var category = Category.Create("Drinks", null);

        category.Update("Beverages", "All kinds of drinks");

        Assert.Equal("Beverages", category.Name);
        Assert.Equal("All kinds of drinks", category.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Update_WithEmptyName_Throws(string name)
    {
        var category = Category.Create("Drinks", null);

        Assert.Throws<DomainException>(() => category.Update(name, null));
    }
}
