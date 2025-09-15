// =====================================================
// File: OptionPortfolio.Tests/StockLegTests.cs
// =====================================================
using OptionPortfolio.Core;
using Xunit;

public class StockLegTests
{
    [Fact]
    public void StockPayoff_IsLinearInSpot()
    {
        var leg = new StockLeg(price: 24, quantity: 50);
        double[] spot = { 20, 24, 30 };
        double[] expected = { 1000.0, 1200.0, 1500.0 };
        TestHelpers.AssertArraysEqual(expected, leg.Payoff(spot));
    }

    [Fact]
    public void StockPnL_IsPayoffMinusCost()
    {
        var leg = new StockLeg(price: 24, quantity: 50); // cost = 1200
        double[] spot = { 20, 24, 30 }; // payoff: [1000,1200,1500]
        double[] expected = { -200.0, 0.0, 300.0 };
        TestHelpers.AssertArraysEqual(expected, leg.PnL(spot));
    }
}