using ELearningAPI.Application.Exceptions;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Exceptions;

public class ValidationExceptionTests
{
    [Fact]
    public void Constructor_WithMessageAndErrors_ShouldInitializeProperties()
    {
        // Arrange
        var errors = new Dictionary<string, string[]>
            {
                { "Email", new[] { "Email is required", "Email is not valid" } },
                { "Password", new[] { "Password must be at least 8 characters" } }
            };
        var message = "Validation failed";

        // Act
        var exception = new ValidationException(message, errors);

        // Assert
        exception.Message.Should().Be(message);
        exception.StatusCode.Should().Be(400);
        exception.Code.Should().Be("VALIDATION_ERROR");
        exception.Errors.Should().BeEquivalentTo(errors);
    }

    [Fact]
    public void Constructor_WithOnlyMessage_ShouldInitializeEmptyErrors()
    {
        // Act
        var exception = new ValidationException("Missing fields");

        // Assert
        exception.Message.Should().Be("Missing fields");
        exception.StatusCode.Should().Be(400);
        exception.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_WithOnlyErrors_ShouldSetDefaultMessage()
    {
        // Arrange
        var errors = new Dictionary<string, string[]>
            {
                { "Username", new[] { "Username is required" } }
            };

        // Act
        var exception = new ValidationException(errors);

        // Assert
        exception.Message.Should().Be("One or more validation errors occurred.");
        exception.Errors.Should().BeEquivalentTo(errors);
        exception.Code.Should().Be("VALIDATION_ERROR");
        exception.StatusCode.Should().Be(400);
    }

    [Fact]
    public void Constructor_WithNullErrors_ShouldInitializeEmptyDictionary()
    {
        // Act
        var exception = new ValidationException("Test", null);

        // Assert
        exception.Errors.Should().BeEmpty();
    }

    [Fact]
    public void GetAllErrorMessages_ShouldReturnFormattedString()
    {
        // Arrange
        var errors = new Dictionary<string, string[]>
            {
                { "Name", new[] { "Name is required" } },
                { "Age", new[] { "Age must be over 18", "Age must be a number" } }
            };
        var exception = new ValidationException(errors);

        // Act
        var result = exception.GetAllErrorMessages();

        // Assert
        var expectedLines = new[]
        {
                "Name: Name is required",
                "Age: Age must be over 18",
                "Age: Age must be a number"
            };

        var resultLines = result.Split('\n').Select(line => line.Trim()).ToArray();
        resultLines.Should().BeEquivalentTo(expectedLines);
    }

    [Fact]
    public void GetAllErrorMessages_WithEmptyErrors_ShouldReturnEmptyString()
    {
        // Arrange
        var exception = new ValidationException(new Dictionary<string, string[]>());

        // Act
        var result = exception.GetAllErrorMessages();

        // Assert
        result.Should().BeEmpty();
    }
}
