using System;
using System.Text;

namespace FizzBuzz.Core {
  /// <summary>
  /// Replaces every 3rd alphanumeric word with "Fizz", every 5th with "Buzz",
  /// and every 15th with "FizzBuzz", leaving whitespace and symbols untouched.
  /// </summary>
  public sealed class FizzBuzzDetector {
    private const int _minInputLength = 7;
    private const int _maxInputLength = 100;
    private const int _fizzInterval = 3;
    private const int _buzzInterval = 5;
    private const string _fizzToken = "Fizz";
    private const string _buzzToken = "Buzz";
    private const string _fizzBuzzToken = "FizzBuzz";

    /// <summary>
    /// Scans <paramref name="input"/> (length 7..100) and replaces matching words
    /// with Fizz, Buzz, or FizzBuzz. Each match counts as 1.
    /// </summary>
    public FizzBuzzResult GetOverlappings(string input) {
      ValidateInput(input);

      var output = new StringBuilder(input.Length + 16);
      int wordIndex = 0;
      int coincidenceCount = 0;
      int index = 0;

      while (index < input.Length) {
        if (!IsAlphanumeric(input[index])) {
          output.Append(input[index]);
          index++;
          continue;
        }

        int wordStart = index;
        index++;

        while (index < input.Length
            && (IsAlphanumeric(input[index]) || IsInternalApostrophe(input, index))) {
          index++;
        }

        wordIndex++;
        string? replacement = ResolveReplacement(wordIndex);

        if (replacement != null) {
          output.Append(replacement);
          coincidenceCount++;
        } else {
          output.Append(input, wordStart, index - wordStart);
        }
      }

      return new FizzBuzzResult(output.ToString(), coincidenceCount);
    }

    private static void ValidateInput(string input) {
      if (input == null) {
        throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
      }

      if (input.Length < _minInputLength || input.Length > _maxInputLength) {
        throw new ArgumentOutOfRangeException(
            nameof(input),
            input.Length,
            $"Input length must be between {_minInputLength} and {_maxInputLength} characters.");
      }
    }

    private static string? ResolveReplacement(int wordIndex) {
      bool isFizz = wordIndex % _fizzInterval == 0;
      bool isBuzz = wordIndex % _buzzInterval == 0;

      if (isFizz && isBuzz) {
        return _fizzBuzzToken;
      }

      if (isFizz) {
        return _fizzToken;
      }

      if (isBuzz) {
        return _buzzToken;
      }

      return null;
    }

    private static bool IsAlphanumeric(char ch) {
      return (ch >= 'a' && ch <= 'z')
          || (ch >= 'A' && ch <= 'Z')
          || (ch >= '0' && ch <= '9');
    }

    private static bool IsInternalApostrophe(string text, int index) {
      return text[index] == '\''
          && index > 0
          && index + 1 < text.Length
          && IsAlphanumeric(text[index - 1])
          && IsAlphanumeric(text[index + 1]);
    }
  }
}
