namespace FizzBuzz.Core {
  /// <summary>
  /// Holds the processed string and total Fizz/Buzz/FizzBuzz match count.
  /// </summary>
  public sealed class FizzBuzzResult {
    /// <summary>Gets the transformed output string.</summary>
    public string Output { get; }

    /// <summary>Gets the number of Fizz, Buzz, and FizzBuzz matches.</summary>
    public int Count { get; }

    /// <summary>Creates a new <see cref="FizzBuzzResult"/>.</summary>
    public FizzBuzzResult(string output, int count) {
      Output = output;
      Count = count;
    }

    /// <summary>Formats the output string and match count for display.</summary>
    public override string ToString() {
      return $"output string:\n{Output}\n\ncount: {Count}";
    }
  }
}
