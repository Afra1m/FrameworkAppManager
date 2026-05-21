using Task1Framework.Models;
using Task1Framework.Validators;
using Xunit;

namespace Task1Framework.Tests;

public class ItemValidatorTests
{
    [Fact]
    public void Validate_ValidRequest_ReturnsNoErrors()
    {
        // Arrange
        var request = new CreateItemRequest
        {
            Name = "Valid Name",
            Price = 100,
            Description = "Valid description"
        };

        // Act
        var errors = ItemValidator.Validate(request);

        // Assert
        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_EmptyName_ReturnsError()
    {
        // Arrange
        var request = new CreateItemRequest { Name = "", Price = 10 };

        // Act
        var errors = ItemValidator.Validate(request);

        // Assert
        Assert.Contains("Name is required.", errors);
    }

    [Fact]
    public void Validate_NameTooLong_ReturnsError()
    {
        // Arrange
        var request = new CreateItemRequest { Name = new string('a', 101), Price = 10 };

        // Act
        var errors = ItemValidator.Validate(request);

        // Assert
        Assert.Contains("Name must not exceed 100 characters.", errors);
    }

    [Fact]
    public void Validate_NegativePrice_ReturnsError()
    {
        // Arrange
        var request = new CreateItemRequest { Name = "Item", Price = -5 };

        // Act
        var errors = ItemValidator.Validate(request);

        // Assert
        Assert.Contains("Price must be non-negative.", errors);
    }

    [Fact]
    public void Validate_PriceTooHigh_ReturnsError()
    {
        // Arrange
        var request = new CreateItemRequest { Name = "Item", Price = 1_500_000 };

        // Act
        var errors = ItemValidator.Validate(request);

        // Assert
        Assert.Contains("Price must not exceed 1,000,000.", errors);
    }

    [Fact]
    public void Validate_DescriptionTooLong_ReturnsError()
    {
        // Arrange
        var request = new CreateItemRequest
        {
            Name = "Item",
            Price = 10,
            Description = new string('b', 501)
        };

        // Act
        var errors = ItemValidator.Validate(request);

        // Assert
        Assert.Contains("Description must not exceed 500 characters.", errors);
    }

    [Fact]
    public void Validate_MultipleErrors_ReturnsAll()
    {
        // Arrange
        var request = new CreateItemRequest { Name = "", Price = -10 };

        // Act
        var errors = ItemValidator.Validate(request);

        // Assert
        Assert.Contains("Name is required.", errors);
        Assert.Contains("Price must be non-negative.", errors);
        Assert.Equal(2, errors.Count);
    }
}