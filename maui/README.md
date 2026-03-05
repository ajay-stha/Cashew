# Cashew .NET MAUI Port (Starter)

This folder contains a MAUI implementation of Cashew's core finance flows:

- Dashboard summary (balance, counts)
- Transaction management (income/expense, categories)
- Budget management (named budgets, spending limits)
- Goals management (savings/spending goals)
- Deep-link transaction import (`amount`, `title`, `notes`, `date`, `category`, `subcategory`, `account`, and `JSON` list payload)

## Run

```bash
dotnet build maui/Cashew.Maui/Cashew.Maui.csproj
```

Then run on your target platform (Android/iOS/Windows/MacCatalyst) with MAUI workloads installed.

## Notes

This is a structural port for MAUI architecture and core functional parity scaffolding. You can continue extending it with:

- persistent SQLite storage
- notifications
- subscriptions/repeating scheduling engine
- cloud sync
- analytics/reports
- localization and theming
