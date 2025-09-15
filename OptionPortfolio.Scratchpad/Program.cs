using OptionPortfolio.Core;
using System;

static double[] Linspace(double start, double end, int count)
{
    if (count < 2) return new[] { start };
    double step = (end - start) / (count - 1);
    var arr = new double[count];
    for (int i = 0; i < count; i++) arr[i] = start + i * step;
    return arr;
}

double[] spotPrices = Linspace(0, 100, 500);

var portfolio = new Portfolio
{
    ExchangeRate = 1.0 // set if you need FX conversion
};

portfolio.AddLeg(new OptionLeg(strike: 26, price: 2.7,   quantity: 100_000, optionType: "put"));
portfolio.AddLeg(new OptionLeg(strike: 30, price: 6.2,   quantity: -50_000, optionType: "put"));
portfolio.AddLeg(new StockLeg (price: 24,  quantity: 50_000));

// Full summary (like Python)
portfolio.Summary(spotPrices);

// Single point diagnostics
portfolio.ExplainPnlAt(spot: 25.0);
portfolio.ExplainPnlAt(spot: 30.0, label: "At-the-money-ish");
