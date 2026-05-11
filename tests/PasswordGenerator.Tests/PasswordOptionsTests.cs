using PasswordGenerator.Core;

namespace PasswordGenerator.Tests;

[TestClass]
public class PasswordOptionsTests
{
    [TestMethod]
    public void Validate_DefaultsAreValid()
    {
        new PasswordOptions().Validate();
    }

    [TestMethod]
    [DataRow(3)]
    [DataRow(0)]
    [DataRow(257)]
    public void Validate_RejectsOutOfRangeLength(int length)
    {
        var opts = new PasswordOptions { Mode = PasswordMode.Characters, Length = length };
        Assert.ThrowsExactly<ArgumentException>(() => opts.Validate());
    }

    [TestMethod]
    public void Validate_RejectsAllCharacterClassesDisabled()
    {
        var opts = new PasswordOptions
        {
            Mode = PasswordMode.Characters,
            IncludeLowercase = false,
            IncludeUppercase = false,
            IncludeDigits = false,
            IncludeSymbols = false
        };
        Assert.ThrowsExactly<ArgumentException>(() => opts.Validate());
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(17)]
    public void Validate_RejectsOutOfRangeWordCount(int wordCount)
    {
        var opts = new PasswordOptions { Mode = PasswordMode.Passphrase, WordCount = wordCount };
        Assert.ThrowsExactly<ArgumentException>(() => opts.Validate());
    }
}
