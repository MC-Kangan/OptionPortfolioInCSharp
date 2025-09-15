using System;
using System.Collections.Generic;
using System.Linq;

namespace OptionPortfolio.Core;

public sealed class Portfolio
{
    private readonly List<ILeg> _legs = new();

    /// <summary>
    /// Optional FX conversion. Applied to printed/returned values in ExplainPnlAt/Summary.
    /// </summary>
    public double ExchangeRate { get; set; } = 1.0;

    public void AddLeg(ILeg leg) => _legs.Add(leg);
    public IReadOnlyList<ILeg> Legs => _legs;

    public double[] TotalPayoff(double[] spot)
    {
        ArgumentNullException.ThrowIfNull(spot);
        var acc = new double[spot.Length];
        foreach (var leg in _legs)
        {
            var y = leg.Payoff(spot);
            for (int i = 0; i < acc.Length; i++) acc[i] += y[i];
        }
        return acc;
    }

    public double[] TotalPnL(double[] spot)
    {
        ArgumentNullException.ThrowIfNull(spot);
        var acc = new double[spot.Length];
        foreach (var leg in _legs)
        {
            var y = leg.PnL(spot);
            for (int i = 0; i < acc.Length; i++) acc[i] += y[i];
        }
        return acc;
    }

    /// <summary>
    /// Print leg-by-leg details at a specific spot (like the Python version).
    /// </summary>
    public void ExplainPnlAt(double spot, string? label = null)
    {
        if (!string.IsNullOrWhiteSpace(label))
            Console.WriteLine($"\n-- Details at {label} Spot = {spot:N2} --");
        else
            Console.WriteLine($"\n-- PnL Summary at Spot = {spot:N2} --");

        double totalPnl = 0.0;

        foreach (var leg in _legs)
        {
            // compute payoff/PnL at a single spot (reuse existing methods)
            double payoff = leg.Payoff(new[] { spot })[0] * ExchangeRate;
            double pnl    = leg.PnL(new[] { spot })[0] * ExchangeRate;

            // best-effort access to Quantity/Price for display
            double qty = leg switch
            {
                OptionLeg o => o.Quantity,
                StockLeg s  => s.Quantity,
                _           => 0.0
            };

            double price = leg switch
            {
                OptionLeg o => o.Price * ExchangeRate,
                StockLeg s  => s.Price * ExchangeRate,
                _           => 0.0
            };

            double cost = leg.TotalCost() * ExchangeRate;

            string costSign = cost < 0 ? "-" : "";
            Console.WriteLine($"{leg.Description()}: " +
                              $"Qty={qty:N0}, Price={price:N2}, " +
                              $"Cost={costSign}{Math.Abs(cost):N2}");
            Console.WriteLine($"  ↳ Payoff: {payoff:N2}, PnL: {pnl:N2}");

            totalPnl += pnl;
        }

        Console.WriteLine($"Total PnL: {totalPnl:N2}");
    }

    /// <summary>
    /// Portfolio summary with extrema locations over a spot grid (like the Python version).
    /// </summary>
    public void Summary(double[] spotPrices, double tol = 1e-4)
    {
        ArgumentNullException.ThrowIfNull(spotPrices);
        if (spotPrices.Length == 0) { Console.WriteLine("Empty spot grid."); return; }

        Console.WriteLine("---- Portfolio Summary ----");

        if (Math.Abs(ExchangeRate - 1.0) > 1e-12)
            Console.WriteLine($"\nExchange rate of {ExchangeRate} is applied in the calculation\n");

        double totalCost = _legs.Sum(l => l.TotalCost()) * ExchangeRate;

        var totalPnlArray = TotalPnL(spotPrices).Select(v => v * ExchangeRate).ToArray();
        double maxPnl = totalPnlArray.Max();
        double minPnl = totalPnlArray.Min();

        // Indices where PnL equals max/min within tolerance
        var spotMaxIdx = IndicesWithinTolerance(totalPnlArray, maxPnl, tol);
        var spotMinIdx = IndicesWithinTolerance(totalPnlArray, minPnl, tol);

        (double a, double b) ToRange(int[] idx)
            => (spotPrices[idx.First()], spotPrices[idx.Last()]);

        var (maxA, maxB) = ToRange(spotMaxIdx);
        var (minA, minB) = ToRange(spotMinIdx);

        Console.WriteLine($"Net Premium (Total Cost): {totalCost:N2}");

        if (AreEqual(maxA, maxB))
            Console.WriteLine($"Maximum Gain: {maxPnl:N2} at Spot = {maxA:N2}");
        else
            Console.WriteLine($"Maximum Gain: {maxPnl:N2} from Spot = {maxA:N2} to {maxB:N2}");

        if (AreEqual(minA, minB))
            Console.WriteLine($"Maximum Loss: {minPnl:N2} at Spot = {minA:N2}");
        else
            Console.WriteLine($"Maximum Loss: {minPnl:N2} from Spot = {minA:N2} to {minB:N2}");

        ExplainPnlAt(spotPrices[spotMinIdx.First()], label: "Max Loss");
        ExplainPnlAt(spotPrices[spotMaxIdx.First()], label: "Max Gain");

        Console.WriteLine("---------------------------\n");

        static bool AreEqual(double x, double y) => Math.Abs(x - y) < 1e-12;
    }

    private static int[] IndicesWithinTolerance(double[] arr, double target, double tol)
    {
        var idx = new List<int>();
        for (int i = 0; i < arr.Length; i++)
            if (Math.Abs(arr[i] - target) < tol)
                idx.Add(i);
        return idx.Count > 0 ? idx.ToArray() : new[] { Array.IndexOf(arr, target) };
    }
}
