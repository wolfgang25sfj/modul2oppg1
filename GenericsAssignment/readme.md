# C# Generics Assignment

## Overview
This project demonstrates generic types and classes in C#, including a `Container<T>` class and `IStorable<T>` interface.

## Setup
1. Run `dotnet restore`
2. Build: `dotnet build`
3. Run: `dotnet run`

## Key Features
- **Generic Class (`Container<T>`)**: Stores/retrieves items of type `T` using `List<T>` and returns `T[]`.
- **Interface (`IStorable<T>`)**: Contract for storage ops; promotes flexibility and testability.
- **Extensions**: Constraint `where T : class`; uncomment `FindMax` for `IComparable<T>` example.
- **Real-World Reflection**: Could extend to `Repository<T>` for API/DB CRUD or `Inventory<T>` in games.

## Testing
See `Program.cs` for examples with `string`, `Person`, and interface usage.

Built with .NET 8.0.