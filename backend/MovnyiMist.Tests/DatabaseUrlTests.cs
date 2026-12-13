using MovnyiMist.Api.Data;

namespace MovnyiMist.Tests;

public class DatabaseUrlTests
{
    [Fact]
    public void ToNpgsql_RenderStyleUrl_ReturnsNpgsqlConnectionString()
    {
        // Arrange
        const string url = "postgres://mist_user:p%40ss@dpg-abc.frankfurt-postgres.render.com:5432/movnyi_mist";

        // Act
        var result = DatabaseUrl.ToNpgsql(url);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("Host=dpg-abc.frankfurt-postgres.render.com", result);
        Assert.Contains("Database=movnyi_mist", result);
        Assert.Contains("Username=mist_user", result);
        Assert.Contains("Password=p@ss", result);      // %40 розкодовано
        Assert.Contains("SSL Mode=Prefer", result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ToNpgsql_EmptyValue_ReturnsNull(string? url)
    {
        // Act
        var result = DatabaseUrl.ToNpgsql(url);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ToNpgsql_NotAUrl_ThrowsUriFormatException()
    {
        // Arrange
        const string url = "Host=db;Database=movnyi_mist";

        // Act + Assert
        Assert.Throws<UriFormatException>(() => DatabaseUrl.ToNpgsql(url));
    }
}
