
// =====================================================
// File: OptionPortfolio.Tests/PortfolioTests.cs
// =====================================================
using OptionPortfolio.Core;
using Xunit;

public class PortfolioTests
{
    [Fact]
    public void TotalPnL_EqualsSumOfLegPnL()
    {
        var p = new Portfolio();
        p.AddLeg(new OptionLeg(strike: 26, price: 2.7, quantity: 100_000, optionType: "put"));
        p.AddLeg(new OptionLeg(strike: 30, price: 6.2, quantity: -50_000, optionType: "put"));
        p.AddLeg(new StockLeg (price: 24, quantity: 50_000));

        double[] spot = Linspace(0, 100, 7);

        // manual sum
        var expected = new double[spot.Length];
        foreach (var leg in p.Legs)
        {
            var pnl = leg.PnL(spot);
            for (int i = 0; i < expected.Length; i++) expected[i] += pnl[i];
        }

        var actual = p.TotalPnL(spot);
        TestHelpers.AssertArraysEqual(expected, actual, tol: 1e-6);
    }

    private static double[] Linspace(double start, double end, int count)
    {
        if (count < 2) return new[] { start };
        double step = (end - start) / (count - 1);
        var arr = new double[count];
        for (int i = 0; i < count; i++) arr[i] = start + i * step;
        return arr;
    }
}
