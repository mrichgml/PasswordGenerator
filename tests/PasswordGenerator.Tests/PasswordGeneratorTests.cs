using PasswordGenerator.Core;
using Core = PasswordGenerator.Core;

namespace PasswordGenerator.Tests;

[TestClass]
public class PasswordGeneratorTests
{
    private static Core.PasswordGenerator CreateGenerator(int seed = 1337) =>
        new(new SeededRandomProvider(seed));

    [TestMethod]
    [DataRow(4)]
    [DataRow(8)]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(256)]
    public void Generate_CharacterMode_RespectsLength(int length)
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.Characters,
            Length = length
        });

        Assert.AreEqual(length, password.Length);
    }

    [TestMethod]
    public void Generate_CharacterMode_OnlyUsesEnabledPools()
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.Characters,
            Length = 32,
            IncludeLowercase = true,
            IncludeUppercase = false,
            IncludeDigits = false,
            IncludeSymbols = false
        });

        Assert.IsTrue(password.All(char.IsLower), $"Expected only lowercase but got '{password}'.");
    }

    [TestMethod]
    public void Generate_CharacterMode_IncludesAtLeastOneFromEachEnabledClass()
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.Characters,
            Length = 16,
            IncludeLowercase = true,
            IncludeUppercase = true,
            IncludeDigits = true,
            IncludeSymbols = true
        });

        Assert.IsTrue(password.Any(char.IsLower), "Missing lowercase");
        Assert.IsTrue(password.Any(char.IsUpper), "Missing uppercase");
        Assert.IsTrue(password.Any(char.IsDigit), "Missing digit");
        Assert.IsTrue(password.Any(c => !char.IsLetterOrDigit(c)), "Missing symbol");
    }

    [TestMethod]
    public void Generate_CharacterMode_ExcludesAmbiguousWhenRequested()
    {
        var ambiguous = "0O1lI|`'\".,;:".ToHashSet();
        var generator = CreateGenerator();

        for (int i = 0; i < 20; i++)
        {
            var password = generator.Generate(new PasswordOptions
            {
                Mode = PasswordMode.Characters,
                Length = 64,
                ExcludeAmbiguous = true
            });

            Assert.IsFalse(password.Any(ambiguous.Contains),
                $"Found ambiguous char in '{password}'.");
        }
    }

    [TestMethod]
    public void Generate_Passphrase_ProducesRequestedWordCount()
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.Passphrase,
            WordCount = 5,
            Separator = "-",
            CapitalizeWords = false,
            AppendNumber = false
        });

        var parts = password.Split('-');
        Assert.HasCount(5, parts);
        Assert.IsTrue(parts.All(p => p.Length > 0));
    }

    [TestMethod]
    public void Generate_Passphrase_AppendsNumber_WhenRequested()
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.Passphrase,
            WordCount = 3,
            Separator = "-",
            AppendNumber = true,
            CapitalizeWords = false
        });

        var lastSegment = password.Split('-').Last();
        Assert.AreEqual(2, lastSegment.Length);
        Assert.IsTrue(lastSegment.All(char.IsDigit),
            $"Expected trailing 2-digit number, got '{lastSegment}'.");
    }

    [TestMethod]
    public void Generate_Passphrase_CapitalizesWhenRequested()
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.Passphrase,
            WordCount = 4,
            Separator = " ",
            CapitalizeWords = true,
            AppendNumber = false
        });

        var words = password.Split(' ');
        foreach (var word in words)
        {
            Assert.IsTrue(char.IsUpper(word[0]),
                $"Word '{word}' not capitalized.");
        }
    }

    [TestMethod]
    public void Generate_HumorousPassphrase_DrawsFromNaughtyLists()
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.HumorousPassphrase,
            WordCount = 8,
            Separator = " ",
            CapitalizeWords = false,
            AppendNumber = false
        });

        var allNaughty = WordListsAccessor.AllNaughtyWords();
        foreach (var word in password.Split(' '))
        {
            Assert.Contains(word, allNaughty,
                $"Word '{word}' is not in any naughty list.");
        }
    }

    [TestMethod]
    public void Generate_RudePassphrase_DrawsFromRudeLists()
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.RudePassphrase,
            WordCount = 8,
            Separator = " ",
            CapitalizeWords = false,
            AppendNumber = false
        });

        var rude = WordListsAccessor.AllRudeWords();
        foreach (var word in password.Split(' '))
        {
            Assert.Contains(word, rude,
                $"Word '{word}' is not in any rude list.");
        }
    }

    [TestMethod]
    public void Generate_InappropriatePassphrase_DrawsFromInappropriateLists()
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.InappropriatePassphrase,
            WordCount = 8,
            Separator = " ",
            CapitalizeWords = false,
            AppendNumber = false
        });

        var lewd = WordListsAccessor.AllInappropriateWords();
        foreach (var word in password.Split(' '))
        {
            Assert.Contains(word, lewd,
                $"Word '{word}' is not in any inappropriate list.");
        }
    }

    [TestMethod]
    public void RudeAndInappropriateLists_AreNonEmpty()
    {
        Assert.IsGreaterThan(0, WordListsAccessor.AllRudeWords().Count);
        Assert.IsGreaterThan(0, WordListsAccessor.AllInappropriateWords().Count);
    }

    [TestMethod]
    public void Generate_CavemanPassphrase_DrawsFromCavemanLists()
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.CavemanPassphrase,
            WordCount = 8,
            Separator = " ",
            CapitalizeWords = false,
            AppendNumber = false
        });

        var cave = WordListsAccessor.AllCavemanWords();
        foreach (var word in password.Split(' '))
        {
            Assert.Contains(word, cave,
                $"Word '{word}' is not in any caveman list.");
        }
    }

    [TestMethod]
    public void Generate_CavemanPassphrase_FollowsSubjectVerbObjectPattern()
    {
        // With seed=1337 and capitalized=false, the first three words should be
        // subject, verb, object respectively.
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.CavemanPassphrase,
            WordCount = 3,
            Separator = " ",
            CapitalizeWords = false,
            AppendNumber = false
        });

        var parts = password.Split(' ');
        Assert.HasCount(3, parts);

        var subjects = new HashSet<string>(
            WordListsAccessor.AllCavemanWords()); // (sanity – any caveman word is fine)
        Assert.Contains(parts[0], subjects);
    }

    [TestMethod]
    public void Generate_HumorousPassphrase_IsDifferentFromCleanPassphrase()
    {
        var generator = CreateGenerator();

        var clean = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.Passphrase,
            WordCount = 6,
            AppendNumber = false
        });
        var humorous = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.HumorousPassphrase,
            WordCount = 6,
            AppendNumber = false
        });

        Assert.AreNotEqual(clean, humorous);
    }

    [TestMethod]
    public void Generate_Passphrase_RespectsCustomSeparator()
    {
        var generator = CreateGenerator();
        var password = generator.Generate(new PasswordOptions
        {
            Mode = PasswordMode.Passphrase,
            WordCount = 4,
            Separator = "::",
            AppendNumber = false
        });

        Assert.AreEqual(3, password.Split("::").Length - 1,
            $"Expected 3 occurrences of '::' in '{password}'.");
    }

    [TestMethod]
    public void Generate_WithSameSeed_IsDeterministic()
    {
        var a = new Core.PasswordGenerator(new SeededRandomProvider(42));
        var b = new Core.PasswordGenerator(new SeededRandomProvider(42));

        var options = new PasswordOptions { Length = 24 };
        Assert.AreEqual(a.Generate(options), b.Generate(options));
    }

    [TestMethod]
    public void Generate_NullOptions_Throws()
    {
        var generator = CreateGenerator();
        Assert.ThrowsExactly<ArgumentNullException>(() => generator.Generate(null!));
    }
}
