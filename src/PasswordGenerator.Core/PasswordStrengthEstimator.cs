namespace PasswordGenerator.Core;

/// <summary>
/// Strength bucket reported by <see cref="PasswordStrengthEstimator"/>.
/// </summary>
public enum PasswordStrengthLevel
{
    VeryWeak,
    Weak,
    Fair,
    Strong,
    VeryStrong
}

/// <summary>
/// Result of estimating the strength of a generated password.
/// </summary>
/// <param name="EntropyBits">Approximate Shannon entropy in bits.</param>
/// <param name="Level">Coarse strength bucket.</param>
public readonly record struct PasswordStrength(double EntropyBits, PasswordStrengthLevel Level)
{
    /// <summary>
    /// Human-friendly label, e.g. "Strong".
    /// </summary>
    public string Label => Level switch
    {
        PasswordStrengthLevel.VeryWeak => "Very Weak",
        PasswordStrengthLevel.Weak => "Weak",
        PasswordStrengthLevel.Fair => "Fair",
        PasswordStrengthLevel.Strong => "Strong",
        PasswordStrengthLevel.VeryStrong => "Very Strong",
        _ => "Unknown"
    };
}

/// <summary>
/// Simple entropy-based strength estimator. Not a substitute for a real
/// breached-password check, but useful for guiding the UI.
/// </summary>
public static class PasswordStrengthEstimator
{
    /// <summary>
    /// Estimate the strength of <paramref name="password"/>. Treats the password as a
    /// uniformly random draw from the inferred alphabet.
    /// </summary>
    public static PasswordStrength Estimate(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return new PasswordStrength(0, PasswordStrengthLevel.VeryWeak);
        }

        int alphabet = 0;
        if (password.Any(char.IsLower)) alphabet += 26;
        if (password.Any(char.IsUpper)) alphabet += 26;
        if (password.Any(char.IsDigit)) alphabet += 10;
        if (password.Any(c => !char.IsLetterOrDigit(c))) alphabet += 33;
        if (alphabet == 0) alphabet = 1;

        double entropy = password.Length * Math.Log2(alphabet);
        var level = entropy switch
        {
            < 28 => PasswordStrengthLevel.VeryWeak,
            < 36 => PasswordStrengthLevel.Weak,
            < 60 => PasswordStrengthLevel.Fair,
            < 90 => PasswordStrengthLevel.Strong,
            _ => PasswordStrengthLevel.VeryStrong
        };

        return new PasswordStrength(entropy, level);
    }
}
