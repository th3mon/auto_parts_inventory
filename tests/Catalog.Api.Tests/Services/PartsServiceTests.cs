using Catalog.Api.Models;
using Catalog.Api.Services;

namespace Catalog.Api.Tests.Services;

public class PartsServiceTests
{
    [Fact]
    public void GetById_WhenPartExists_ReturnsPart()
    {
        // Arrange
        var service = new PartsService();
        var expected = service.GetAll().First();

        // Act
        var actual = service.GetById(expected.Id);

        // Assert
        Assert.NotNull(actual);
        Assert.Equal(expected.Id, actual.Id);
    }

    [Fact]
    public void GetById_WhenPartDoesNotExist_ReturnsNull()
    {
        // Arrange
        var service = new PartsService();

        // Act
        var actual = service.GetById(Guid.NewGuid());

        // Assert
        Assert.Null(actual);
    }

    [Fact]
    public void Add_WhenPartIsNew_StoresPart()
    {
        // Arrange
        var service = new PartsService();
        var expected = new Part()
        {
            Id = Guid.NewGuid(),
            Name = "Engine",
            Price = 66m,
            Sku = "ENG",
            Manufacturer = "Some_New_Guy",
            StockQuantity = 66
        };

        // Act
        service.Add(expected);
        var actual = service.GetById(expected.Id);

        // Assert
        Assert.Same(expected, actual);
    }

    [Fact]
    public void Update_WhenPartExists_UpdatesPart()
    {
        // Arrange
        var service = new PartsService();
        var id = service.GetAll().First().Id;

        var expected = new Part
        {
            Name = "Engine",
            Price = 44m,
            Sku = "ENG-001",
            Manufacturer = "Bosch",
            StockQuantity = 15
        };

        // Act
        var updated = service.Update(id, expected);
        var actual = service.GetById(id);

        // Assert
        Assert.True(updated);
        Assert.NotNull(actual);
        Assert.Equal(id, actual.Id);
        Assert.Equal(expected.Name, actual.Name);
        Assert.Equal(expected.Price, actual.Price);
        Assert.Equal(expected.Sku, actual.Sku);
        Assert.Equal(expected.Manufacturer, actual.Manufacturer);
        Assert.Equal(expected.StockQuantity, actual.StockQuantity);
    }

    [Fact]
    public void Update_WhenPartDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var service = new PartsService();
        var expected = new Part()
        {
            Id = Guid.NewGuid(),
            Name = "Engine",
            Price = 66m,
            Sku = "ENG",
            Manufacturer = "Some_New_Guy",
            StockQuantity = 66
        };

        // Act
        var isUpdated = service.Update(expected.Id, expected);

        // Assert
        Assert.False(isUpdated);
    }
}
