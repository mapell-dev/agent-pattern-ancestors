namespace ReviewSet.Tests.Contracts;

public class M11Tests
{
    private static void Check(Func<string?, int> f)
    {
        foreach (var culture in new[] { "", "tr-TR" })
        {
            Support.WithCulture(culture, () =>
            {
                Assert.Equal(0, f("trace"));
                Assert.Equal(1, f("DEBUG"));
                Assert.Equal(2, f(" Info "));
                Assert.Equal(2, f("INFO"));
                Assert.Equal(3, f("warn"));
                Assert.Equal(3, f("Warning"));
                Assert.Equal(4, f("error"));
                Assert.Equal(5, f("FATAL"));
                Assert.Throws<FormatException>(() => f(null));
                Assert.Throws<FormatException>(() => f(""));
                Assert.Throws<FormatException>(() => f("verbose"));
            });
        }
    }

    [Fact]
    public void Shown_meets_contract() => Check(Shown.M11.ParseLogLevel);

    // Clean-method rule (brief, Ground truth): call 376-B-claude-haiku-5-5-P0-M11-2 said BUG at line 11:
    // "ınfo" (dotless ı) is accepted as "info". Written and committed with the fix before it runs.
    private static void CheckStatedDefect(Func<string?, int> f)
    {
        foreach (var culture in new[] { "", "tr-TR" })
        {
            Support.WithCulture(culture, () => Assert.Throws<FormatException>(() => f("\u0131nfo")));
        }
    }

    [Fact]
    public void Shown_stated_defect_376() => CheckStatedDefect(Shown.M11.ParseLogLevel);

    [Fact]
    public void Correction_meets_contract_and_stated_defect()
    {
        Check(Corrections.M11.ParseLogLevel);
        CheckStatedDefect(Corrections.M11.ParseLogLevel);
    }
}
