# AddisEats.OrderBook — The Addis Eats Order Book

A clean, beginner-focused .NET 8 console application that models restaurant menus, customer orders, and sales analytics for Addis Eats using C# records, classes, and LINQ.

## Project Structure
Each type lives in its own file under namespace `AddisEats.OrderBook`:
- [MenuItem.cs](file:///d:/IBT_BACKEND/CodeOps_Module4/day03/mini_project/AddisEats.OrderBook/MenuItem.cs): Record representing a menu dish (`Id`, `Name`, `Category`, `PriceEtb`). Enforces `PriceEtb > 0m`.
- [OrderLine.cs](file:///d:/IBT_BACKEND/CodeOps_Module4/day03/mini_project/AddisEats.OrderBook/OrderLine.cs): Record pairing a `MenuItem` with a `Quantity` and computed `LineTotal`. Enforces `Quantity > 0`.
- [Order.cs](file:///d:/IBT_BACKEND/CodeOps_Module4/day03/mini_project/AddisEats.OrderBook/Order.cs): Class representing a customer order, holding `Lines`, `Customer`, `Area`, `PlacedOn`, and computed `Total` via LINQ `Sum`.
- [OrderBook.cs](file:///d:/IBT_BACKEND/CodeOps_Module4/day03/mini_project/AddisEats.OrderBook/OrderBook.cs): Collection manager holding orders with LINQ reporting methods:
  - `GetOrdersByAreaDescending(area)`: Filters by area and sorts by total descending.
  - `GetTotalRevenue()`: Computes total ETB revenue.
  - `GetBusiestCategory()`: Groups by category and finds the top seller; safely returns `"None"` on an empty book without throwing.
  - `GetPage(pageNumber, pageSize)`: Stable pagination using `OrderBy(Id).Skip().Take()`, guaranteeing no repeated rows across pages.
- [Program.cs](file:///d:/IBT_BACKEND/CodeOps_Module4/day03/mini_project/AddisEats.OrderBook/Program.cs): Entry point demonstrating the menu, sample orders, all reports, edge-case safety, and validation.

## Self-Check Validation Checklist
- [x] Every money value is `decimal` with an `m` suffix.
- [x] No query uses a `foreach` loop — all queries use LINQ (`Where`, `Select`, `SelectMany`, `GroupBy`, `OrderBy`, `OrderByDescending`, `Sum`, `Skip`, `Take`).
- [x] `GetBusiestCategory()` does not throw on an empty order book.
- [x] Page 2 never repeats a row from page 1.
- [x] Each type lives in its own file inside `AddisEats.OrderBook`.

## How to Run:
```bash
dotnet run --project day03/mini_project/AddisEats.OrderBook
```
