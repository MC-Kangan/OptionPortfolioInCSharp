
// =====================================================
// File: OptionPortfolio.Tests/TestHelpers.cs
// (xUnit only; no FluentAssertions)
// =====================================================
using Xunit;

public static class TestHelpers
{
    public static void AssertArraysEqual(double[] expected, double[] actual, double tol = 1e-9)
    {
        Assert.NotNull(expected);
        Assert.NotNull(actual);
        Assert.Equal(expected.Length, actual.Length);
        for (int i = 0; i < expected.Length; i++)
            Assert.True(Math.Abs(expected[i] - actual[i]) <= tol,
                $"Index {i}: expected {expected[i]} but was {actual[i]}");
    }
}