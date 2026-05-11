using PasswordGenerator.Core;

namespace PasswordGenerator.Tests;

/// <summary>
/// Test-only helper that exposes the internal <c>WordLists</c> in a usable form.
/// </summary>
internal static class WordListsAccessor
{
    public static HashSet<string> AllNaughtyWords()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var w in WordLists.NaughtyAdjectives) set.Add(w);
        foreach (var w in WordLists.NaughtyNouns)      set.Add(w);
        foreach (var w in WordLists.NaughtyVerbs)      set.Add(w);
        foreach (var w in WordLists.NaughtyInterjections) set.Add(w);
        return set;
    }

    public static HashSet<string> AllRudeWords()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var w in WordLists.RudeAdjectives) set.Add(w);
        foreach (var w in WordLists.RudeNouns)      set.Add(w);
        foreach (var w in WordLists.RudeVerbs)      set.Add(w);
        return set;
    }

    public static HashSet<string> AllInappropriateWords()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var w in WordLists.InappropriateAdjectives) set.Add(w);
        foreach (var w in WordLists.InappropriateNouns)      set.Add(w);
        foreach (var w in WordLists.InappropriateVerbs)      set.Add(w);
        return set;
    }

    public static HashSet<string> AllCavemanWords()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var w in WordLists.CavemanSubjects) set.Add(w);
        foreach (var w in WordLists.CavemanVerbs)    set.Add(w);
        foreach (var w in WordLists.CavemanObjects)  set.Add(w);
        foreach (var w in WordLists.CavemanGrunts)   set.Add(w);
        return set;
    }

    public static IReadOnlyCollection<string> CleanWords => WordLists.CleanWords;
}
