using PowerOfTwo.Core;
using Xunit;

namespace PowerOfTwo.Tests;

public class CalculatorTests
{
    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(7, 3)]
    [InlineData(8, 3)]
    [InlineData(9, 4)]
    public void FindMinK_ReturnsCorrectValue(int n, int expected)
    {
        Assert.Equal(expected, Calculator.FindMinK(n));
    }

    [Fact]
    public void FindMinK_ThrowsOnNonPositive()
    {
        Assert.Throws<ArgumentException>(() => Calculator.FindMinK(0));
        Assert.Throws<ArgumentException>(() => Calculator.FindMinK(-5));
    }
}