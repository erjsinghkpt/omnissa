# 01 - C# Fundamentals

This module starts with a runnable .NET console program and builds the language basics needed for the rest of the learning path.

## Run It

From the repository root:

```powershell
dotnet run
```

The sample in the root `Program.cs` models a small device inventory and demonstrates:

- Top-level statements.
- A typed `record` for immutable device data.
- A service class that owns filtering behavior.
- Nullable reference types.
- Collection initialization.
- LINQ filtering and aggregation.
- String interpolation and formatted output.

## Learning Sequence

### 1. Project and Runtime

Understand the relationship between the .NET SDK, a `.csproj` file, source files, build output, and the runtime. Useful commands:

```powershell
dotnet restore
dotnet build
dotnet run
dotnet clean
```

The project currently targets `net10.0`. The platform is commonly called modern .NET; it continues the technology that was previously branded .NET Core.

### 2. Types and Data

Practice choosing appropriate types:

- `string` for text.
- `int` for whole-number values.
- `bool` for true/false state.
- `DateTimeOffset` for timestamps with an offset.
- `record` for value-like data models.
- `List<T>` for an ordered mutable collection.

Use nullable annotations intentionally. A `string?` may be missing; a `string` should not be null.

### 3. Behavior

Move behavior into methods and classes when it has a clear responsibility. The sample uses `DeviceInventory` to keep device filtering separate from the application entry point.

### 4. LINQ

Read the query in `GetCompliantDevices` from left to right:

1. Start with all devices.
2. Keep devices whose compliance state is `true`.
3. Order them by device name.
4. Materialize the result as a list.

### 5. Testing Exercises

After running the sample, extend it with these changes:

1. Add a second platform and print a count by platform.
2. Add a `LastSeen` property and find devices not seen in the last seven days.
3. Add a method that returns devices matching a serial-number fragment.
4. Handle an empty inventory without throwing an exception.
5. Add a separate test project and cover compliant, non-compliant, and empty cases.

## Exit Checklist

- [ ] Explain the purpose of the `.csproj` file.
- [ ] Create and use a class, record, method, list, and conditional expression.
- [ ] Explain the difference between a value type and a reference type.
- [ ] Use nullable reference warnings as design feedback.
- [ ] Write at least five LINQ queries and explain each one.
- [ ] Add tests for normal, boundary, and invalid input.
- [ ] Build successfully from a clean checkout.

## Next Module

Continue to `02-AdvancedCSharp` after the exercises and exit checklist are complete. The next module adds dependency injection, reusable abstractions, serialization, and more deliberate API design.
