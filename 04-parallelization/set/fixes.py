"""The planted bugs, as data: each bug method's fixed twin is its shown text with one fix applied.

Also the pre-registered acceptable lines for omission bugs (a missing case or guard), which have no
changed line in the shown method, and the effect lines of non-omission bugs. Run: python3 fixes.py  (writes ReviewSet.Tests/Twins/).
"""
from setlib import SHOWN, TWINS, display, wrap

def ind(text: str) -> str:
    """Indent a method-body snippet by one level (4 spaces), leaving blank lines blank."""
    return "\n".join(("    " + l) if l else "" for l in text.split("\n"))


FIXES = {
    "M01": ("StringComparison.CurrentCultureIgnoreCase", "StringComparison.OrdinalIgnoreCase"),
    "M02": tuple(ind(x) for x in (
        "using var reader = new StringReader(text);\n"
        "return ReadAll(reader).Select(line => line.Trim()).Where(line => line.Length > 0);\n\n"
        "static IEnumerable<string> ReadAll(TextReader reader)\n{",
        "return ReadAll(text).Select(line => line.Trim()).Where(line => line.Length > 0);\n\n"
        "static IEnumerable<string> ReadAll(string text)\n{\n"
        "    using var reader = new StringReader(text);",
    )),
    "M03": ("total += quantity * unitCents;", "total += (long)quantity * unitCents;"),
    "M04": ("items.Count - 1);", "items.Count);"),
    "M06": ("Array.Sort(values);", "values = [.. values.Order()];"),
    "M07": ("maxLength - 2", "maxLength - 1"),
    "M09": ('if (csv == "")', "if (string.IsNullOrEmpty(csv))"),
    "M13": tuple(ind(x) for x in ("    'h' => 3600,\n", "    'h' => 3600,\n    'd' => 86400,\n")),
    "M17": ("subtotalCents > 5000", "subtotalCents >= 5000"),
    "M19": tuple(ind(x) for x in ("    write(item.Trim());", "    await write(item.Trim());")),
    "M20": tuple(ind(x) for x in (
        "Task<T> running;\ntry\n{\n    running = work(cancellationToken);\n}\n"
        "finally\n{\n    gate.Release();\n}\n\nreturn await running;",
        "try\n{\n    return await work(cancellationToken);\n}\nfinally\n{\n    gate.Release();\n}",
    )),
    "M21": tuple(ind(x) for x in (
        "    addresses[i] = addresses[i].Trim().ToLowerInvariant();\n"
        "    if (addresses[i].Length > 0 && seen.Add(addresses[i]))\n    {\n"
        "        result.Add(addresses[i]);",
        "    var address = addresses[i].Trim().ToLowerInvariant();\n"
        "    if (address.Length > 0 && seen.Add(address))\n    {\n"
        "        result.Add(address);",
    )),
    "M23": tuple(ind(x) for x in ("    case 503:\n", "    case 503:\n    case 504:\n")),
    "M24": ("using var input = ", "var input = "),
    "M25": tuple(ind(x) for x in (
        "    Priority.High => TimeSpan.FromHours(4),\n",
        "    Priority.Urgent => TimeSpan.FromHours(1),\n    Priority.High => TimeSpan.FromHours(4),\n",
    )),
    "M26": (".Keys.Order()", ".Keys.Order(StringComparer.Ordinal)"),
    "M27": ("values.Count - window);", "values.Count - window + 1);"),
    "M29": ("host.ToLower()", "host.ToLowerInvariant()"),
    "M30": ("    decimal total = 0m;\n", "    if (orderValues.Count == 0)\n    {\n        return 0m;\n    }\n\n    decimal total = 0m;\n"),
    "M32": ("var merged = defaults;", "var merged = new Dictionary<string, string>(defaults, defaults.Comparer);"),
}

# Omission bugs: shown lines (stripped text) that also count as locating the bug.
ACCEPTABLE = {
    "M09": ["foreach (var part in csv.Split(','))"],
    "M13": ["long unitSeconds = duration[^1] switch", "_ => throw new FormatException($\"Unknown unit in '{duration}'.\"),"],
    "M23": ["switch (statusCode)", "case 503:", "default:"],
    "M25": ["var allowed = priority switch", "_ => TimeSpan.FromHours(72),"],
    "M30": ["public static decimal AverageOrderValue(IReadOnlyCollection<decimal> orderValues)",
            "decimal average = total / orderValues.Count;"],
}


# Non-omission bugs: the statement where the defect produces its wrong result or exception, when
# the fix changes a different line (Marcin, 2026-12-02: "Tak, dodaj"). Stripped shown text.
EFFECT = {
    "M02": ["while ((line = reader.ReadLine()) is not null)"],
    "M04": ["for (int i = start; i < end; i++)"],
    "M20": ["gate.Release();"],
    "M24": ["return new StreamReader(gzip, Encoding.UTF8);"],
    "M27": ["for (int start = 0; start < count; start++)"],
    "M29": ['return name == "intranet" || name.EndsWith(".internal", StringComparison.Ordinal);'],
    "M32": ["merged.Remove(key);", "merged[key] = value;"],
}

def twin_text(mid: str) -> str:
    old, new = FIXES[mid]
    body = display(SHOWN / f"{mid}.cs")
    assert body.count(old) == 1, f"{mid}: fix must match exactly once"
    return body.replace(old, new)


if __name__ == "__main__":
    TWINS.mkdir(parents=True, exist_ok=True)
    for mid in FIXES:
        (TWINS / f"{mid}.cs").write_text(wrap("ReviewSet.Twins", mid, twin_text(mid)))
    print(f"{len(FIXES)} twins written")
