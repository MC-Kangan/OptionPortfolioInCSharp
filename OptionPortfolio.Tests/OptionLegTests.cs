// =====================================================
// File: OptionPortfolio.Tests/OptionLegTests.cs
// =====================================================
using OptionPortfolio.Core;
using Xunit;

public class OptionLegTests
{
    [Fact]
    public void CallPayoff_WorksForBasicSpots()
    {
        var leg = new OptionLeg(strike: 30, price: 2, quantity: 1, optionType: "call");
        double[] spot = { 20, 30, 35 };
        double[] expected = { 0.0, 0.0, 5.0 };
        TestHelpers.AssertArraysEqual(expected, leg.Payoff(spot));
    }

    [Fact]
    public void PutPayoff_WorksForBasicSpots()
    {
        var leg = new OptionLeg(strike: 30, price: 2, quantity: 1, optionType: "put");
        double[] spot = { 20, 30, 35 };
        double[] expected = { 10.0, 0.0, 0.0 };
        TestHelpers.AssertArraysEqual(expected, leg.Payoff(spot));
    }

    [Fact]
    public void PnL_IsPayoffMinusTotalCost()
    {
        var leg = new OptionLeg(strike: 30, price: 2, quantity: 3, optionType: "call");
        // total cost = 6
        double[] spot = { 30, 33, 40 }; // payoff: [0, 9, 30]
        double[] expected = { -6.0, 3.0, 24.0 };
        TestHelpers.AssertArraysEqual(expected, leg.PnL(spot));
    }

    [Fact]
    public void InvalidOptionType_Throws()
    {
        Assert.Throws<ArgumentException>(() => new OptionLeg(30, 2, 1, "not-a-type"));
    }
}