# FizzBuzzDetector

C# (.NET 8) implementation of `FizzBuzzDetector.GetOverlappings`. Replaces every 3rd alphanumeric word with `Fizz`, every 5th with `Buzz`, and every 15th with `FizzBuzz`, keeping original whitespace and punctuation intact.

## Projects

- `src/FizzBuzz.Core` - `FizzBuzzDetector` and `FizzBuzzResult`
- `src/FizzBuzz.Console` - console demo running the sample input (or text passed via args)
- `tests/FizzBuzz.Tests` - xUnit unit tests

## Usage

Requires .NET 8 SDK.

```bash
dotnet build
dotnet test
dotnet run --project src/FizzBuzz.Console
```

You can also pass custom text directly:

```bash
dotnet run --project src/FizzBuzz.Console -- "One two three four five six"
```
