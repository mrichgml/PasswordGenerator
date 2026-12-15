# PasswordGenerator

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-ffdd00?style=flat&logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/mrichardsons)

A small, fast, slightly silly Windows password generator written in C# / WPF.

It can produce six flavors of password:

1. **Characters** — classic random character password, configurable length and character classes.
2. **Passphrase** — XKCD-style multi-word passphrase from a clean English word list.
3. **Humorous passphrase (PG-13)** — mildly inappropriate / toilet humor. Funny but probably not work-email material.
4. **Rude passphrase (R-rated)** — strong profanity. Definitely NSFW.
5. **Inappropriate passphrase (NSFW)** — crude sexual + scatological language. Use only where appropriate.
6. **Caveman passphrase** — `Ugg-Smash-Rock-Ugh-42`. SFW. Builds short subject-verb-object grunt sentences.

All modes use a cryptographically strong RNG (`System.Security.Cryptography.RandomNumberGenerator`).

> **A note on the spicy modes:** the rude/inappropriate word lists contain profanity and crude language by design, but they deliberately **exclude slurs targeting people** (race, sexuality, gender, ability, religion, etc.). The vibe is "South Park / British sitcom", not "harassment".

![overview](docs/screenshot-placeholder.png)

## Project layout

```
PasswordGenerator/
├── PasswordGenerator.sln
├── src/
│   ├── PasswordGenerator.Core/      # Pure C# library: generation + strength estimation
│   │   ├── PasswordGenerator.cs
│   │   ├── PasswordOptions.cs
│   │   ├── PasswordStrengthEstimator.cs
│   │   ├── IRandomProvider.cs
│   │   └── WordLists.cs
│   └── PasswordGenerator.App/       # WPF UI (Windows-only, net9.0-windows)
│       ├── App.xaml
│       ├── MainWindow.xaml
│       └── MainWindow.xaml.cs
└── tests/
    └── PasswordGenerator.Tests/     # MSTest v4 unit tests
```

## Requirements

* Windows 10/11
* [.NET 9 SDK](https://dotnet.microsoft.com/download) (any 9.x or later)

## Build & run

From the solution root:

```powershell
# Restore + build everything
dotnet build

# Run the WPF app
dotnet run --project src\PasswordGenerator.App

# Run the unit tests (MSTest)
dotnet test
```

## Using the app

1. Pick a **Mode**: *Characters*, *Passphrase*, or *Humorous passphrase*.
2. Tweak the options (length, character classes, word count, separator…).
3. Click **Generate** (or just press <kbd>Enter</kbd>).
4. Click **Copy** to copy the result to your clipboard.

The colored bar under the password is a rough strength meter based on
estimated Shannon entropy (bits = `length × log2(alphabet)`).

| Level        | Approx. entropy |
| ------------ | --------------- |
| Very Weak    | < 28 bits       |
| Weak         | 28 – 35 bits    |
| Fair         | 36 – 59 bits    |
| Strong       | 60 – 89 bits    |
| Very Strong  | 90 + bits       |

## Using the library directly

```csharp
using PasswordGenerator.Core;

var generator = new PasswordGenerator();

// Random 20-char password with all character classes.
string a = generator.Generate(new PasswordOptions
{
    Mode = PasswordMode.Characters,
    Length = 20
});

// 5-word clean passphrase.
string b = generator.Generate(new PasswordOptions
{
    Mode = PasswordMode.Passphrase,
    WordCount = 5,
    Separator = "-",
    AppendNumber = true
});

// Humorous passphrase, no number on the end.
string c = generator.Generate(new PasswordOptions
{
    Mode = PasswordMode.HumorousPassphrase,
    WordCount = 4,
    Separator = "_",
    AppendNumber = false
});

// Rude passphrase (R-rated profanity).
string d = generator.Generate(new PasswordOptions
{
    Mode = PasswordMode.RudePassphrase,
    WordCount = 4
});

// Inappropriate passphrase (NSFW).
string e = generator.Generate(new PasswordOptions
{
    Mode = PasswordMode.InappropriatePassphrase,
    WordCount = 4
});
```

For tests you can pass a `SeededRandomProvider` so generation is deterministic:

```csharp
var generator = new PasswordGenerator(new SeededRandomProvider(seed: 42));
```

## A word about the spicy modes

There are three increasingly-spicy passphrase modes:

| Mode | Vibe | Example flavor |
| ---- | ---- | -------------- |
| `HumorousPassphrase` | PG-13 toilet humor | `Smelly-Gremlin-Yeeting-Pickle-42` |
| `RudePassphrase`     | R-rated profanity, no slurs | `Damn-Asshat-Roasting-Wanker-07` |
| `InappropriatePassphrase` | NSFW: crude sexual + scatological | `Filthy-Dickhead-Smashing-Boner-19` |

All three deliberately **exclude slurs targeting people** — no racial,
homophobic, transphobic, ableist, etc. terms. The goal is silly / crude /
edgy, not "got you fired *and* sued".

If you want to tweak the lists (swap words in/out, soften, add categories),
edit [`src/PasswordGenerator.Core/WordLists.cs`](src/PasswordGenerator.Core/WordLists.cs).
The tests will keep you honest about generated words still belonging to one
of the corresponding lists.

## Testing

The test project uses **MSTest v4**. Run:

```powershell
dotnet test
```

Tests cover:

* Option validation (length and word-count bounds, at-least-one-pool rule).
* Character-mode length, included pools, and ambiguous-character filtering.
* At-least-one character from each enabled class.
* Passphrase word count, custom separator, capitalization, trailing number.
* Humorous mode draws only from the naughty word lists.
* Strength estimator buckets and entropy.
* Deterministic output for a fixed seed.

## License

MIT. Have fun. Don't use this to secure anything you actually care about
without also using a real password manager.

## Support
If you find this useful, you can [buy me a coffee](https://buymeacoffee.com/mrichardsons) ☕
