# OptionPortfolio (C#/.NET 8)

Option pricing **portfolio** playground in C# with clean, testable core logic and a lightweight console "scratchpad" for quick analysis (Python-notebook style).

* **Core**: `OptionPortfolio.Core` (library) – Option/Stock legs, Portfolio math
* **Scratchpad**: `OptionPortfolio.Scratchpad` (console) – quick experiments
* **Tests**: `OptionPortfolio.Tests` (xUnit) – unit tests

> Cross‑platform: Core and Scratchpad run on macOS, Linux, and Windows (requires .NET 8 SDK). An optional Windows‑only WinForms UI can be added separately.

---

## Prerequisites

* **.NET 8 SDK** – check with:

  ```bash
  dotnet --version
  ```

---

## Clone

```bash
git clone https://github.com/MC-Kangan/OptionPortfolioInCSharp OptionPortfolio
cd OptionPortfolio
```

---

## Restore & Build

```bash
# restore all NuGet packages
dotnet restore

# build the whole solution
dotnet build -c Release
```

---

## Run the Scratchpad (quick analysis)

The scratchpad mimics a quick Jupyter cell: define legs, compute PnL on a spot grid, print a few values.

```bash
dotnet run --project OptionPortfolio.Scratchpad -c Release
```

You should see sample PnL values printed in the console. Edit `OptionPortfolio.Scratchpad/Program.cs` to try new strategies, strikes, quantities, etc., then re‑run.

---

## Run Tests

Unit tests use **xUnit** only (no extra assertion libs).

```bash
dotnet test -c Release
```

Example output:

```
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 1.23s
```

---

## Project Structure

```
OptionPortfolio/
  OptionPortfolio.sln
  README.md
  .gitignore
  OptionPortfolio.Core/
    OptionPortfolio.Core.csproj
    Legs.cs            # ILeg, OptionLeg, StockLeg
    Portfolio.cs       # Portfolio math, Summary/ExplainPnlAt
  OptionPortfolio.Scratchpad/
    OptionPortfolio.Scratchpad.csproj
    Program.cs         # notebook-like runner, optional PNG plot
  OptionPortfolio.Tests/
    OptionPortfolio.Tests.csproj
    TestHelpers.cs
    OptionLegTests.cs
    StockLegTests.cs
    PortfolioTests.cs
```

---

## Common Commands

```bash
# restore dependencies
dotnet restore

# build solution (Debug or Release)
dotnet build -c Debug

dotnet build -c Release

# run scratchpad
dotnet run --project OptionPortfolio.Scratchpad

# run tests
dotnet test
```

---

## Notes

* **No virtualenv needed**: dependencies are listed per‑project in `.csproj` and restored by `dotnet`.
* **Cross‑platform UI** (optional): for a native desktop UI on macOS/Linux/Windows, consider **Avalonia** (`ScottPlot.Avalonia`). Core math stays unchanged; only the UI host changes.
* **Windows‑only UI** (optional): WinForms/WPF requires targeting `net8.0-windows`.

