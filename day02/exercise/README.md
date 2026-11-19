# Day 02 Exercises: .NET Language Fundamentals I

This directory contains the completed exercises for Day 52:

- **[environment.txt](file:///d:/IBT_BACKEND/CodeOps_Module4/day02/exercise/environment.txt)**: Output of `dotnet --info` capturing SDK version (8.0.427), runtime version, OS architecture, and RID.
- **[AddisEats.Exercises](file:///d:/IBT_BACKEND/CodeOps_Module4/day02/exercise/AddisEats.Exercises)**: Console application executing Exercises 2 through 8:
  - **Exercise 2**: Prints 3-line header (Name, Date formatted `dd MMM yyyy`, Track name).
  - **Exercise 3**: Declares and prints each C# primitive type (`int`, `long`, `decimal`, `double`, `bool`, `char`, `string`, `DateTime`) with realistic Addis Eats values.
  - **Exercise 4**: Formatted receipt with subtotal `1480.50m` and delivery fee `60.00m`, right-aligned in width 10 column with `N2`.
  - **Exercise 5**: Demonstrates integer division truncation (`7 / 2 = 3` vs `(decimal)7 / 2 = 3.5`) with explanatory comments.
  - **Exercise 6**: Demonstrates value type copying (`int`) versus reference type sharing (`List<string>`).
  - **Exercise 7**: Demonstrates three crash-proof ways to read `string?` (`if != null`, `??`, and `?.`).
  - **Exercise 8**: Safe input parsing using `decimal.TryParse`, rejecting invalid numbers and non-positive values, verified with `"four hundred"`.

### How to Run:
```bash
dotnet run --project day02/exercise/AddisEats.Exercises
```
