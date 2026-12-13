using System.ComponentModel.DataAnnotations;
using MovnyiMist.Api.DTOs;

namespace MovnyiMist.Tests;

// Граничні значення імені користувача (ті самі, що в ручному тест-кейсі TC-003).
public class RegisterDtoValidationTests
{
    private static List<ValidationResult> Validate(RegisterDto dto)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true);
        return results;
    }

    [Theory]
    [InlineData(2)]
    [InlineData(60)]
    public void DisplayName_LengthOnBoundary_IsValid(int length)
    {
        // Arrange
        var dto = new RegisterDto { Email = "taras@test.com", Password = "Passw0rd", DisplayName = new string('Т', length) };

        // Act
        var errors = Validate(dto);

        // Assert
        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(61)]
    public void DisplayName_LengthOutsideBoundary_IsRejected(int length)
    {
        // Arrange
        var dto = new RegisterDto { Email = "taras@test.com", Password = "Passw0rd", DisplayName = new string('Т', length) };

        // Act
        var errors = Validate(dto);

        // Assert
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(RegisterDto.DisplayName)));
    }

    [Fact]
    public void EmptyForm_ReturnsErrorForEveryRequiredField()
    {
        // Arrange
        var dto = new RegisterDto();

        // Act
        var errors = Validate(dto);

        // Assert
        var fields = errors.SelectMany(e => e.MemberNames).ToHashSet();
        Assert.Contains(nameof(RegisterDto.Email), fields);
        Assert.Contains(nameof(RegisterDto.DisplayName), fields);
        Assert.Contains(nameof(RegisterDto.Password), fields);
    }
}
