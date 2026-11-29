# Parcel Pricing

A C# class library that calculates the cost of sending an order of parcels.
There is no CLI or API; the library is only used by its xUnit tests.

## How to run

Requirements: [.NET 11 SDK](https://dotnet.microsoft.com/download) and Git.

```bash
git clone https://github.com/Shamalka1994/ParcelPricing.git
cd ParcelPricing
dotnet test
```

## Usage

```csharp
using ParcelPricing.Models;
using ParcelPricing.Services;

var calculator = new ParcelCostCalculator();

List<Parcel> parcels =
[
    new Parcel(5m, 5m, 5m),    // Small $3
    new Parcel(20m, 20m, 20m), // Medium $8
    new Parcel(5m, 15m, 56m)   // Large $15
];

var quote = calculator.CalculateTotalCost(parcels);
// quote.Total == 26m

var speedyQuote = calculator.CalculateTotalCost(parcels, speedyShipping: true);
// speedyQuote.Items prices are unchanged: 3, 8, 15
// speedyQuote.Extras has one item: ("Speedy shipping", 26m)
// speedyQuote.Total == 52m
```

## Progress

| Step   | Status      | Notes |
|--------|-------------|-------|
| Step 1 | Done        | Size comes from the largest dimension, and the categories live in one table. |
| Step 2 | Done        | Speedy shipping is a separate item in `Extras` and doubles the total without changing parcel costs. |
| Step 3 | Not Started |       |
| Step 4 | Not Started |       |
| Step 5 | Not Started |       |

## Design decisions

- `decimal` for money and measurements.
- The size categories are kept in one table (`SizeCategories`) so they're easy to change.
- Order-level charges go in their own `Extras` list, so parcel costs never change.

## Assumptions

See [ASSUMPTIONS.md](ASSUMPTIONS.md).

## Time Taken

- Started: 2026-11-30 06:53 NZDT
- Finished: 2026-11-30 08:52 NZDT
