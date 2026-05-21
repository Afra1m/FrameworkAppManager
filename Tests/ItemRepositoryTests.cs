using System;
using System.Linq;
using System.Threading.Tasks;
using Task1Framework.Models;
using Task1Framework.Services;
using Xunit;

namespace Task1Framework.Tests;

public class ItemRepositoryTests
{
    [Fact]
    public async Task AddAsync_ValidItem_ReturnsItemWithGeneratedId()
    {
        // Arrange
        var repo = new ItemRepository();
        var request = new CreateItemRequest { Name = "Test", Price = 99 };

        // Act
        var item = await repo.AddAsync(request);

        // Assert
        Assert.True(item.Id > 0, "Id should be generated and greater than 0");
        Assert.Equal("Test", item.Name);
        Assert.Equal(99, item.Price);
        
        // Verify we can retrieve it
        var retrieved = await repo.GetByIdAsync(item.Id);
        Assert.NotNull(retrieved);
        Assert.Equal(item.Id, retrieved.Id);
    }

    [Fact]
    public async Task AddAsync_InvalidItem_ThrowsArgumentException()
    {
        // Arrange
        var repo = new ItemRepository();
        var request = new CreateItemRequest { Name = "", Price = -5 };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => repo.AddAsync(request));
        Assert.Contains("Name is required", ex.Message);
        Assert.Contains("Price must be non-negative", ex.Message);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsItem()
    {
        // Arrange
        var repo = new ItemRepository();
        var request = new CreateItemRequest { Name = "Existing", Price = 50 };
        var created = await repo.AddAsync(request);

        // Act
        var found = await repo.GetByIdAsync(created.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal(created.Id, found.Id);
        Assert.Equal("Existing", found.Name);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        var repo = new ItemRepository();

        // Act
        var found = await repo.GetByIdAsync(999);

        // Assert
        Assert.Null(found);
    }

    [Fact]
    public async Task GetAllAsync_WithoutFilter_ReturnsAllItems()
    {
        // Arrange
        var repo = new ItemRepository();
        await repo.AddAsync(new CreateItemRequest { Name = "A", Price = 10 });
        await repo.AddAsync(new CreateItemRequest { Name = "B", Price = 20 });

        // Act
        var all = await repo.GetAllAsync();

        // Assert
        Assert.Equal(2, all.Count());
    }

    [Fact]
    public async Task GetAllAsync_WithNameFilter_ReturnsFilteredItems()
    {
        // Arrange
        var repo = new ItemRepository();
        await repo.AddAsync(new CreateItemRequest { Name = "Apple", Price = 10 });
        await repo.AddAsync(new CreateItemRequest { Name = "Banana", Price = 20 });
        await repo.AddAsync(new CreateItemRequest { Name = "Apricot", Price = 30 });

        // Act
        var filtered = await repo.GetAllAsync(nameFilter: "ap");

        // Assert
        Assert.Equal(2, filtered.Count());
        Assert.Contains(filtered, i => i.Name == "Apple");
        Assert.Contains(filtered, i => i.Name == "Apricot");
    }

    [Fact]
    public async Task GetAllAsync_WithSortByName_ReturnsSorted()
    {
        // Arrange
        var repo = new ItemRepository();
        await repo.AddAsync(new CreateItemRequest { Name = "Zebra", Price = 10 });
        await repo.AddAsync(new CreateItemRequest { Name = "Apple", Price = 20 });
        await repo.AddAsync(new CreateItemRequest { Name = "Orange", Price = 30 });

        // Act
        var sorted = await repo.GetAllAsync(sortBy: "name");

        // Assert
        var names = sorted.Select(i => i.Name).ToList();
        Assert.Equal(new[] { "Apple", "Orange", "Zebra" }, names);
    }
}