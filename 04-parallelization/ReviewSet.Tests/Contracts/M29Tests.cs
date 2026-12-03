namespace ReviewSet.Tests.Contracts;

public class M29Tests
{
    private static void Check(Func<string, bool> f)
    {
        foreach (var culture in new[] { "", "en-US", "tr-TR" })
        {
            Support.WithCulture(culture, () =>
            {
                Assert.True(f("intranet"));
                Assert.True(f("INTRANET"));
                Assert.True(f("wiki.internal"));
                Assert.True(f("WIKI.INTERNAL"));
                Assert.True(f("wiki.internal."));
                Assert.False(f("internal"));
                Assert.False(f("myintranet"));
                Assert.False(f("wiki.internal.example.com"));
            });
        }
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M29.IsInternalHost));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M29.IsInternalHost);
}
