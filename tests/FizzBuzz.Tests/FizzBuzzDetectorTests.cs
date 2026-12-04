using System;
using FizzBuzz.Core;
using Xunit;

namespace FizzBuzz.Tests {
  /// <summary>
  /// Unit tests for <see cref="FizzBuzzDetector"/>.
  /// </summary>
  public sealed class FizzBuzzDetectorTests {
    private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

    [Fact]
    public void GetOverlappings_WithSpecificationExample_ReturnsExpectedOutputAndCount() {
      const string input =
          "Mary had a little lamb\n" +
          "Little lamb, little lamb\n" +
          "Mary had a little lamb\n" +
          "It's fleece was white as snow";

      const string expectedOutput =
          "Mary had Fizz little Buzz\n" +
          "Fizz lamb, little Fizz\n" +
          "Buzz had Fizz little lamb\n" +
          "FizzBuzz fleece was Fizz as Buzz";

      FizzBuzzResult result = _detector.GetOverlappings(input);

      Assert.Equal(expectedOutput, result.Output);
      Assert.Equal(9, result.Count);
    }

    [Fact]
    public void GetOverlappings_WithNullInput_ThrowsArgumentNullException() {
      Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null!));
    }

    [Fact]
    public void GetOverlappings_WhenInputTooShort_ThrowsArgumentOutOfRangeException() {
      Assert.Throws<ArgumentOutOfRangeException>(() => _detector.GetOverlappings("123456"));
    }

    [Fact]
    public void GetOverlappings_WhenInputTooLong_ThrowsArgumentOutOfRangeException() {
      string oversizedInput = new string('a', 101);

      Assert.Throws<ArgumentOutOfRangeException>(() => _detector.GetOverlappings(oversizedInput));
    }

    [Fact]
    public void GetOverlappings_AtExactMinimumLength_ReplacesThirdWord() {
      const string input = "a b c d";

      FizzBuzzResult result = _detector.GetOverlappings(input);

      Assert.Equal("a b Fizz d", result.Output);
      Assert.Equal(1, result.Count);
    }

    [Fact]
    public void GetOverlappings_WithSymbolsAndAlphanumericWords_SkipsSymbolsAndReplacesWords() {
      const string input = "a1, 200! ---\nx99 & 42...\n5th!";
      const string expected = "a1, 200! ---\nFizz & 42...\nBuzz!";

      FizzBuzzResult result = _detector.GetOverlappings(input);

      Assert.Equal(expected, result.Output);
      Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetOverlappings_WithFewerThanThreeWords_ReturnsUnchangedWithZeroCount() {
      const string input = "Hello, world!";

      FizzBuzzResult result = _detector.GetOverlappings(input);

      Assert.Equal(input, result.Output);
      Assert.Equal(0, result.Count);
    }
  }
}
