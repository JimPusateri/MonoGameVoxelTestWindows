using MonoGameVoxelTestWindows.Gameplay;
using Xunit;

namespace MonoGameVoxelTestWindows.Tests;

public sealed class CurrencyFormatterTests
{
    [Theory]
    [InlineData(0, "0 B")]
    [InlineData(1, "1 B")]
    [InlineData(15, "15 B")]
    [InlineData(99, "99 B")]
    [InlineData(100, "1.00 R")]
    [InlineData(150, "1.50 R")]
    [InlineData(523, "5.23 R")]
    [InlineData(9999, "99.99 R")]
    [InlineData(10000, "1.00 G")]
    [InlineData(10500, "1.05 G")]
    [InlineData(123456, "12.34 G")]
    [InlineData(1234567, "123.45 G")]
    public void FormatCost_VariousAmounts_FormatsCorrectly(int costInBlue, string expected)
    {
        // Act
        string result = CurrencyFormatter.FormatCost(costInBlue);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetCostComponents_Below100_ReturnsBlueWithNoDecimals()
    {
        // Act
        var (value, denom, decimals) = CurrencyFormatter.GetCostComponents(50);

        // Assert
        Assert.Equal(50, value);
        Assert.Equal("B", denom);
        Assert.Equal(0, decimals);
    }

    [Fact]
    public void GetCostComponents_Between100And9999_ReturnsRedWith2Decimals()
    {
        // Act
        var (value, denom, decimals) = CurrencyFormatter.GetCostComponents(523);

        // Assert
        Assert.Equal(5.23, value);
        Assert.Equal("R", denom);
        Assert.Equal(2, decimals);
    }

    [Fact]
    public void GetCostComponents_10000OrMore_ReturnsGreenWith2Decimals()
    {
        // Act
        var (value, denom, decimals) = CurrencyFormatter.GetCostComponents(10500);

        // Assert
        Assert.Equal(1.05, value);
        Assert.Equal("G", denom);
        Assert.Equal(2, decimals);
    }

    [Fact]
    public void GetCostComponents_Exactly100_ReturnsRedAsOnePointZero()
    {
        // Act
        var (value, denom, decimals) = CurrencyFormatter.GetCostComponents(100);

        // Assert
        Assert.Equal(1.00, value);
        Assert.Equal("R", denom);
        Assert.Equal(2, decimals);
    }

    [Fact]
    public void GetCostComponents_Exactly10000_ReturnsGreenAsOnePointZero()
    {
        // Act
        var (value, denom, decimals) = CurrencyFormatter.GetCostComponents(10000);

        // Assert
        Assert.Equal(1.00, value);
        Assert.Equal("G", denom);
        Assert.Equal(2, decimals);
    }

    [Theory]
    [InlineData(99, "99 B")]
    [InlineData(100, "1.00 R")]
    [InlineData(9999, "99.99 R")]
    [InlineData(10000, "1.00 G")]
    public void FormatCost_BoundaryValues_TransitionsCorrectly(int costInBlue, string expected)
    {
        // Act
        string result = CurrencyFormatter.FormatCost(costInBlue);

        // Assert
        Assert.Equal(expected, result);
    }
}
