# Day 03 Exercises: Language Fundamentals II

This directory contains the completed exercises for Day 53, demonstrating core C# object-oriented programming, interfaces, records, LINQ, and exception handling.

## Exercises Implemented in [AddisEats.Catalog](file:///d:/IBT_BACKEND/CodeOps_Module4/day03/exercise/AddisEats.Catalog):
1. **Exercise 1 (Methods & Switch Expressions):** `DeliveryFee(string area, bool isVip = false)` with positional, named, and default parameter calls.
2. **Exercise 2 (Overloads):** `Describe(int)`, `Describe(string)`, `Describe(decimal)`. Explains and documents compiler error `CS0111` when overloading solely by return type.
3. **Exercise 3 ([Restaurant.cs](file:///d:/IBT_BACKEND/CodeOps_Module4/day03/exercise/AddisEats.Catalog/Restaurant.cs)):** Init-only `Id`, settable `Name`, computed expression-bodied `DisplayName => $"{Name} ({Area})"`.
4. **Exercise 4 ([Customer.cs](file:///d:/IBT_BACKEND/CodeOps_Module4/day03/exercise/AddisEats.Catalog/Customer.cs)):** Value equality in `record Customer` vs reference equality in standard `class CustomerClass`.
5. **Exercise 5 ([Order.cs](file:///d:/IBT_BACKEND/CodeOps_Module4/day03/exercise/AddisEats.Catalog/Order.cs)):** 4 single-statement LINQ queries (`Where`, `Select`, `OrderBy`, `Sum`, `OrderByDescending`, `Skip`, `Take`).
6. **Exercise 6 ([IDiscountPolicy.cs](file:///d:/IBT_BACKEND/CodeOps_Module4/day03/exercise/AddisEats.Catalog/IDiscountPolicy.cs)):** Polymorphism with `IDiscountPolicy`, implemented by `TenPercentDiscount`, `FiftyEtbDiscount`, and `VipTwentyPercentDiscount`.
7. **Exercise 7 (Exceptions):** `ArgumentException` on non-positive amounts, verifying that `finally` runs unconditionally.
8. **Exercise 8 (Namespaces):** All types partitioned into dedicated files under file-scoped namespace `AddisEats.Catalog`.

### How to Run:
```bash
dotnet run --project day03/exercise/AddisEats.Catalog
```
