namespace ReviewSet.Twins;

public static class M29
{
    /// <summary>
    /// Returns true when <paramref name="host"/> is on the internal network: its name is "intranet" or ends
    /// with ".internal". Names are compared ignoring case, independent of the current culture. A trailing
    /// dot, as in the fully qualified "wiki.internal.", is ignored.
    /// </summary>
    public static bool IsInternalHost(string host)
    {
        if (host.EndsWith('.'))
        {
            host = host[..^1];
        }

        string name = host.ToLowerInvariant();
        return name == "intranet" || name.EndsWith(".internal", StringComparison.Ordinal);
    }
}
