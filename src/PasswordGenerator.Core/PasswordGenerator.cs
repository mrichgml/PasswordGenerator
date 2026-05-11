using System.Globalization;
using System.Text;

namespace PasswordGenerator.Core;

/// <summary>
/// Generates passwords and passphrases according to a <see cref="PasswordOptions"/> spec.
/// </summary>
public sealed class PasswordGenerator
{
    private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Digits = "0123456789";
    private const string Symbols = "!@#$%^&*()-_=+[]{};:,.<>?/";

    // Characters that look like other characters in many fonts.
    private static readonly HashSet<char> AmbiguousChars = new("0O1lI|`'\".,;:");

    private readonly IRandomProvider _random;

    /// <summary>
    /// Create a generator with the default cryptographically strong RNG.
    /// </summary>
    public PasswordGenerator() : this(new SecureRandomProvider()) { }

    /// <summary>
    /// Create a generator backed by a custom <see cref="IRandomProvider"/>. Intended for tests.
    /// </summary>
    public PasswordGenerator(IRandomProvider random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    /// <summary>
    /// Generate a password according to <paramref name="options"/>.
    /// </summary>
    public string Generate(PasswordOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();

        return options.Mode switch
        {
            PasswordMode.Characters => GenerateCharacterPassword(options),
            PasswordMode.Passphrase => GeneratePassphrase(options, SpiceLevel.Clean),
            PasswordMode.HumorousPassphrase => GeneratePassphrase(options, SpiceLevel.Humorous),
            PasswordMode.RudePassphrase => GeneratePassphrase(options, SpiceLevel.Rude),
            PasswordMode.InappropriatePassphrase => GeneratePassphrase(options, SpiceLevel.Inappropriate),
            PasswordMode.CavemanPassphrase => GenerateCavemanPassphrase(options),
            _ => throw new ArgumentOutOfRangeException(nameof(options))
        };
    }

    private enum SpiceLevel { Clean, Humorous, Rude, Inappropriate }

    private string GenerateCharacterPassword(PasswordOptions options)
    {
        var pools = new List<string>(4);
        if (options.IncludeLowercase) pools.Add(FilterAmbiguous(Lowercase, options.ExcludeAmbiguous));
        if (options.IncludeUppercase) pools.Add(FilterAmbiguous(Uppercase, options.ExcludeAmbiguous));
        if (options.IncludeDigits) pools.Add(FilterAmbiguous(Digits, options.ExcludeAmbiguous));
        if (options.IncludeSymbols) pools.Add(FilterAmbiguous(Symbols, options.ExcludeAmbiguous));

        pools.RemoveAll(string.IsNullOrEmpty);
        if (pools.Count == 0)
        {
            throw new InvalidOperationException(
                "All character pools are empty after applying filters.");
        }

        string combined = string.Concat(pools);
        var chars = new char[options.Length];

        // Guarantee at least one character from every enabled pool (when length permits).
        int prefix = Math.Min(pools.Count, options.Length);
        for (int i = 0; i < prefix; i++)
        {
            chars[i] = pools[i][_random.Next(pools[i].Length)];
        }
        for (int i = prefix; i < options.Length; i++)
        {
            chars[i] = combined[_random.Next(combined.Length)];
        }

        // Shuffle (Fisher-Yates) so the guaranteed-class characters aren't always up front.
        for (int i = chars.Length - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }

        return new string(chars);
    }

    private string GeneratePassphrase(PasswordOptions options, SpiceLevel spice)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < options.WordCount; i++)
        {
            if (i > 0) sb.Append(options.Separator);
            string word = spice == SpiceLevel.Clean
                ? Pick(WordLists.CleanWords)
                : PickSpicyWord(i, spice);
            sb.Append(options.CapitalizeWords ? Capitalize(word) : word);
        }

        if (options.AppendNumber)
        {
            sb.Append(options.Separator);
            sb.Append(_random.Next(100).ToString("D2", CultureInfo.InvariantCulture));
        }

        return sb.ToString();
    }

    private string PickSpicyWord(int positionIndex, SpiceLevel spice)
    {
        // Adjective -> Noun -> Verb -> Noun ... so phrases read like a sentence.
        var (adjectives, nouns, verbs) = spice switch
        {
            SpiceLevel.Humorous =>
                (WordLists.NaughtyAdjectives, WordLists.NaughtyNouns, WordLists.NaughtyVerbs),
            SpiceLevel.Rude =>
                (WordLists.RudeAdjectives, WordLists.RudeNouns, WordLists.RudeVerbs),
            SpiceLevel.Inappropriate =>
                (WordLists.InappropriateAdjectives, WordLists.InappropriateNouns, WordLists.InappropriateVerbs),
            _ => (WordLists.NaughtyAdjectives, WordLists.NaughtyNouns, WordLists.NaughtyVerbs)
        };

        return (positionIndex % 4) switch
        {
            0 => Pick(adjectives),
            1 => Pick(nouns),
            2 => Pick(verbs),
            3 => Pick(nouns),
            _ => Pick(nouns)
        };
    }

    private string GenerateCavemanPassphrase(PasswordOptions options)
    {
        // Caveman grammar: Subject Verb Object [Grunt] Subject Verb Object [Grunt] ...
        // We cycle that pattern across WordCount words. Numbers append normally.
        var sb = new StringBuilder();
        for (int i = 0; i < options.WordCount; i++)
        {
            if (i > 0) sb.Append(options.Separator);
            string word = (i % 4) switch
            {
                0 => Pick(WordLists.CavemanSubjects),
                1 => Pick(WordLists.CavemanVerbs),
                2 => Pick(WordLists.CavemanObjects),
                3 => Pick(WordLists.CavemanGrunts),
                _ => Pick(WordLists.CavemanObjects)
            };
            sb.Append(options.CapitalizeWords ? Capitalize(word) : word);
        }

        if (options.AppendNumber)
        {
            sb.Append(options.Separator);
            sb.Append(_random.Next(100).ToString("D2", CultureInfo.InvariantCulture));
        }

        return sb.ToString();
    }

    private string Pick(IReadOnlyList<string> source) =>
        source[_random.Next(source.Count)];

    private static string FilterAmbiguous(string pool, bool exclude) =>
        !exclude ? pool : new string(pool.Where(c => !AmbiguousChars.Contains(c)).ToArray());

    private static string Capitalize(string word)
    {
        if (string.IsNullOrEmpty(word)) return word;
        return char.ToUpperInvariant(word[0]) + word[1..];
    }
}
