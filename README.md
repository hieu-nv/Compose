# Compose

A C# library for functional composition using operator overloading, enabling elegant pipeline-style function chaining.

## Overview

Compose provides two generic structs that wrap functions and enable composing them using the `|` (pipe) operator, similar to functional programming languages like F# or Elixir.

## Core Types

### `F<T>` - Endomorphic Functions

`F<T>` wraps functions of type `T -> T` (functions that take and return the same type).

```csharp
F<int> double = new(x => x * 2);
F<int> addThree = new(x => x + 3);

var composed = double | addThree;
Console.WriteLine(composed(5)); // 13 (5 * 2 + 3)
```

### `G<T, V>` - Transformation Functions

`G<T, V>` wraps functions of type `T -> V` (functions that transform from one type to another).

```csharp
F<int> square = new(x => x * x);
G<int, string> toString = new(x => x.ToString());

var composed = square | toString;
Console.WriteLine(composed(5)); // "25"
```

## Composition Rules

The `|` operator composes functions **left-to-right** (execution order):

- `F<T> | F<T>` → `F<T>` - Chain endomorphic functions
- `F<T> | G<T, V>` → `G<T, V>` - Chain endomorphism with transformation

```csharp
// Pipeline: multiply by 2 → add 3 → square → convert to string
IEnumerable<F<int>> funcs = [
    new(x => x * 2),
    new(x => x + 3),
    new(x => x * x)
];
G<int, string> toString = new(x => x.ToString());

var composed = funcs.Aggregate((a, b) => a | b) | toString;
Console.WriteLine(composed(5)); // "169" ((5*2+3)^2 = 13^2 = 169)
```

## Features

- **Implicit conversions**: Automatically converts between `Func<T, T>`, `Func<T, V>` and wrapped types
- **Type-safe composition**: Compile-time guarantees for valid function chains
- **Immutable structs**: All types are immutable readonly structs
- **Natural syntax**: Pipeline-style composition using familiar operators

## Getting Started

### Prerequisites

- .NET 10.0 SDK or later

### Running the Example

```bash
dotnet run
```

Expected output:

```
169
```

### Building

```bash
dotnet build
```

## Use Cases

- Data transformation pipelines
- Middleware composition
- Processing chains with multiple steps
- Functional programming patterns in C#

## License

MIT
