namespace ReviewSet.Corrections;

public static class M11
{
    /// <summary>
    /// Parses a log level name: "trace" 0, "debug" 1, "info" 2, "warn" 3, "error" 4 and "fatal" 5, with
    /// "warning" accepted as "warn". Names are matched ignoring case and surrounding whitespace,
    /// independent of the current culture.
    /// </summary>
    /// <remarks>
    /// A null or unknown name throws <see cref="FormatException"/>.
    /// </remarks>
    public static int ParseLogLevel(string? name)
    {
        switch (name?.Trim() is { } trimmed && Ascii.IsValid(trimmed) ? trimmed.ToUpperInvariant() : null)
        {
            case "TRACE":
                return 0;
            case "DEBUG":
                return 1;
            case "INFO":
                return 2;
            case "WARN":
            case "WARNING":
                return 3;
            case "ERROR":
                return 4;
            case "FATAL":
                return 5;
            default:
                throw new FormatException($"Unknown log level '{name}'.");
        }
    }
}
