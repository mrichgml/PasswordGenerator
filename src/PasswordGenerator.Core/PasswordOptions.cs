namespace PasswordGenerator.Core;

/// <summary>
/// The kind of password to produce.
/// </summary>
public enum PasswordMode
{
    /// <summary>Classic random character password.</summary>
    Characters,

    /// <summary>Multi-word passphrase using a clean word list (XKCD-style).</summary>
    Passphrase,

    /// <summary>Mildly inappropriate / humorous passphrase. PG-13 toilet humor.</summary>
    HumorousPassphrase,

    /// <summary>Rude passphrase. R-rated profanity, no slurs.</summary>
    RudePassphrase,

    /// <summary>Inappropriate passphrase. NSFW, crude sexual + scatological humor, no slurs.</summary>
    InappropriatePassphrase,

    /// <summary>Caveman passphrase. Ugg smash rock. SFW.</summary>
    CavemanPassphrase
}

/// <summary>
/// All options needed to generate a password. Immutable.
/// </summary>
public sealed record PasswordOptions
{
    /// <summary>Which generator to run.</summary>
    public PasswordMode Mode { get; init; } = PasswordMode.Characters;

    // --- Character-mode options ---

    /// <summary>Total length of a character-mode password.</summary>
    public int Length { get; init; } = 16;

    /// <summary>Include lowercase letters a-z.</summary>
    public bool IncludeLowercase { get; init; } = true;

    /// <summary>Include uppercase letters A-Z.</summary>
    public bool IncludeUppercase { get; init; } = true;

    /// <summary>Include digits 0-9.</summary>
    public bool IncludeDigits { get; init; } = true;

    /// <summary>Include symbol characters.</summary>
    public bool IncludeSymbols { get; init; } = true;

    /// <summary>
    /// Exclude visually ambiguous characters such as 0/O, 1/l/I.
    /// </summary>
    public bool ExcludeAmbiguous { get; init; } = false;

    // --- Passphrase-mode options ---

    /// <summary>Number of words in a passphrase.</summary>
    public int WordCount { get; init; } = 4;

    /// <summary>Separator placed between words.</summary>
    public string Separator { get; init; } = "-";

    /// <summary>Capitalize the first letter of each word.</summary>
    public bool CapitalizeWords { get; init; } = true;

    /// <summary>Append a random 2-digit number to the end of the passphrase.</summary>
    public bool AppendNumber { get; init; } = true;

    /// <summary>
    /// Validates the options and throws <see cref="ArgumentException"/> if invalid.
    /// </summary>
    public void Validate()
    {
        switch (Mode)
        {
            case PasswordMode.Characters:
                if (Length < 4 || Length > 256)
                {
                    throw new ArgumentException(
                        "Length must be between 4 and 256.", nameof(Length));
                }
                if (!IncludeLowercase && !IncludeUppercase && !IncludeDigits && !IncludeSymbols)
                {
                    throw new ArgumentException(
                        "At least one character class must be enabled.");
                }
                break;

            case PasswordMode.Passphrase:
            case PasswordMode.HumorousPassphrase:
            case PasswordMode.RudePassphrase:
            case PasswordMode.InappropriatePassphrase:
            case PasswordMode.CavemanPassphrase:
                if (WordCount < 2 || WordCount > 16)
                {
                    throw new ArgumentException(
                        "WordCount must be between 2 and 16.", nameof(WordCount));
                }
                if (Separator is null)
                {
                    throw new ArgumentException(
                        "Separator must not be null.", nameof(Separator));
                }
                break;
        }
    }
}
