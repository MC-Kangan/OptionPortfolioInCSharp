namespace OptionPortfolio.Core;

public interface ILeg
{
    double[] Payoff(double[] spot);
    double[] PnL(double[] spot);
    double   TotalCost();
    string   Description();
}

public sealed class OptionLeg : ILeg
{
    public double Strike { get; }
    public double Price  { get; }
    public double Quantity { get; }
    public string OptionType { get; } // "call" or "put"

    public OptionLeg(double strike, double price, double quantity, string optionType)
    {
        Strike = strike;
        Price = price;
        Quantity = quantity;
        OptionType = optionType?.Trim().ToLowerInvariant()
            ?? throw new ArgumentNullException(nameof(optionType));
        if (OptionType != "call" && OptionType != "put")
            throw new ArgumentException("optionType must be 'call' or 'put'");
    }

    public double[] Payoff(double[] spot)
    {
        ArgumentNullException.ThrowIfNull(spot);
        var y = new double[spot.Length];
        if (OptionType == "call")
        {
            for (int i = 0; i < spot.Length; i++)
                y[i] = Quantity * Math.Max(spot[i] - Strike, 0.0);
        }
        else
        {
            for (int i = 0; i < spot.Length; i++)
                y[i] = Quantity * Math.Max(Strike - spot[i], 0.0);
        }
        return y;
    }

    public double[] PnL(double[] spot)
    {
        var y = Payoff(spot);
        double cost = TotalCost();
        for (int i = 0; i < y.Length; i++) y[i] -= cost;
        return y;
    }

    public double TotalCost() => Price * Quantity;

    public string Description()
    {
        var dir = Quantity > 0 ? "Long" : "Short";
        return $"{dir} {OptionType.ToUpper()} @ {Strike}";
    }
}

public sealed class StockLeg : ILeg
{
    public double Price { get; }
    public double Quantity { get; }

    public StockLeg(double price, double quantity)
    {
        Price = price;
        Quantity = quantity;
    }

    public double[] Payoff(double[] spot)
    {
        ArgumentNullException.ThrowIfNull(spot);
        var y = new double[spot.Length];
        for (int i = 0; i < spot.Length; i++)
            y[i] = Quantity * spot[i];
        return y;
    }

    public double[] PnL(double[] spot)
    {
        var y = Payoff(spot);
        double cost = TotalCost();
        for (int i = 0; i < y.Length; i++) y[i] -= cost;
        return y;
    }

    public double TotalCost() => Price * Quantity;

    public string Description()
    {
        var dir = Quantity > 0 ? "Long" : "Short";
        return $"{dir} Stock @ {Price:F2}";
    }
}
