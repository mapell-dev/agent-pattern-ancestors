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
}
