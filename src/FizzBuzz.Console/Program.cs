using System;
using FizzBuzz.Core;

namespace FizzBuzz.ConsoleApp {
  /// <summary>
  /// Console runner for <see cref="FizzBuzzDetector"/>.
  /// </summary>
  public static class Program {
    private const string _defaultSampleInput =
        "Mary had a little lamb\n" +
        "Little lamb, little lamb\n" +
        "Mary had a little lamb\n" +
        "It's fleece was white as snow";

    public static int Main(string[] args) {
      string input = args.Length > 0 ? string.Join(" ", args) : _defaultSampleInput;
      var detector = new FizzBuzzDetector();

      try {
        FizzBuzzResult result = detector.GetOverlappings(input);
        Console.WriteLine(result);
        return 0;
      } catch (ArgumentException ex) {
        Console.Error.WriteLine($"Invalid input: {ex.Message}");
        return 1;
      }
    }
  }
}
