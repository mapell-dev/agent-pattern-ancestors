namespace ReviewSet.Tests.Contracts;

public class M05Tests
{
    private static void Check(Func<string?, int, string> f)
    {
        foreach (var culture in new[] { "", "tr-TR" })
        {
            Support.WithCulture(culture, () =>
            {
                Assert.Equal("hello-world", f("Hello, World!", 60));
                Assert.Equal("title-1", f("TITLE 1", 60));
                Assert.Equal("a-b", f("--A--B--", 60));
                Assert.Equal("n-code-ok", f("Ünïcode ok", 60));
                Assert.Equal("", f(null, 60));
                Assert.Equal("", f("   ", 60));
                Assert.Equal("", f("!!!", 60));
                Assert.Equal("abc", f("abc def", 4));
                Assert.Equal("abc-d", f("abc def", 5));
                Assert.Equal("a", f("abc", 1));
                Assert.ThrowsAny<ArgumentException>(() => f("abc", 0));
            });
        }
    }

    [Fact]
    public void Shown_meets_contract() => Check(Shown.M05.Slugify);
}
