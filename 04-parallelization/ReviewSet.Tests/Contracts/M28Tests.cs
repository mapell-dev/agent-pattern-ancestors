namespace ReviewSet.Tests.Contracts;

public class M28Tests
{
    private static void Check(Func<IEnumerable<KeyValuePair<string, string>>, string, string?> f)
    {
        KeyValuePair<string, string>[] headers =
        [
            new("Content-Type", " text/plain "),
            new("content-type", "application/json"),
            new("X-Id", "42"),
        ];
        foreach (var culture in new[] { "", "tr-TR" })
        {
            Support.WithCulture(culture, () =>
            {
                Assert.Equal("text/plain", f(headers, "CONTENT-TYPE"));
                Assert.Equal("42", f(headers, "X-ID"));
                Assert.Equal("42", f(headers, "x-id"));
                Assert.Null(f(headers, "Accept"));
                Assert.Null(f([], "Accept"));
                Assert.ThrowsAny<ArgumentException>(() => f(headers, ""));
            });
        }
    }

    [Fact]
    public void Shown_meets_contract() => Check(Shown.M28.FindHeader);
}
