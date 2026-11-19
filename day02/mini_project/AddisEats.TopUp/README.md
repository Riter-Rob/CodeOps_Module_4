# AddisEats.TopUp — TeleBirr Top-Up Calculator

A clean, learner-friendly .NET 8 console application that processes TeleBirr mobile top-ups for Addis Eats customers, applies tiered bonuses using C# switch expressions, and prints a formatted summary receipt.

## Requirements Satisfied
- [x] Holds top-ups in a `List<TopUpEntry>`.
- [x] Captures customer name, mobile network (`Ethio Telecom` or `Safaricom`), and top-up amount in ETB.
- [x] Validates amounts using `decimal.TryParse`: rejects invalid strings, zero or negative values, and amounts exceeding `5,000 ETB`.
- [x] Applies network bonus using a **C# switch expression**:
  - `5%` for Ethio Telecom
  - `3%` for Safaricom
  - `0%` otherwise
- [x] Adds an extra `20 ETB` bonus for any top-up of `1,000 ETB` or more.
- [x] Uses `decimal` with `m` suffix everywhere — no `double` used for currency.
- [x] Displays a tabular output with formatted alignment (`N2`) and a grand total row.

## Running the Application
```bash
dotnet run --project day02/mini_project/AddisEats.TopUp
```
