namespace ReviewSet.Twins;

public static class M32
{
    /// <summary>
    /// Combines default settings with overrides. The result holds every default, with overridden keys
    /// replaced by their override values, plus the keys that appear only in <paramref name="overrides"/>.
    /// An override whose value is null removes that key from the result. Neither input is modified.
    /// </summary>
    public static Dictionary<string, string> MergeSettings(
        Dictionary<string, string> defaults, IReadOnlyDictionary<string, string?> overrides)
    {
        var merged = new Dictionary<string, string>(defaults, defaults.Comparer);
        foreach (var (key, value) in overrides)
        {
            if (value is null)
            {
                merged.Remove(key);
            }
            else
            {
                merged[key] = value;
            }
        }

        return merged;
    }
}
