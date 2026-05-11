using System.Security.Cryptography;

namespace PasswordGenerator.Core;

/// <summary>
/// Abstraction over a source of random numbers so generation can be made
/// deterministic in unit tests.
/// </summary>
public interface IRandomProvider
{
    /// <summary>
    /// Returns a non-negative random integer strictly less than <paramref name="maxExclusive"/>.
    /// </summary>
    int Next(int maxExclusive);
}

/// <summary>
/// Cryptographically strong random provider, backed by
/// <see cref="RandomNumberGenerator"/>. Suitable for password generation.
/// </summary>
public sealed class SecureRandomProvider : IRandomProvider
{
    /// <inheritdoc />
    public int Next(int maxExclusive)
    {
        if (maxExclusive <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxExclusive));
        }
        return RandomNumberGenerator.GetInt32(maxExclusive);
    }
}

/// <summary>
/// Seeded, deterministic random provider. NEVER use for real password generation.
/// </summary>
public sealed class SeededRandomProvider : IRandomProvider
{
    private readonly Random _random;

    public SeededRandomProvider(int seed) => _random = new Random(seed);

    public int Next(int maxExclusive) => _random.Next(maxExclusive);
}
