namespace ReviewSet.Tests.Contracts;

public class M01Tests
{
    private static void Check(Func<IEnumerable<string>, IReadOnlyList<string>, List<string>> f)
    {
        foreach (var culture in new[] { "", "en-US", "tr-TR" })
        {
            Support.WithCulture(culture, () =>
            {
                Assert.Equal(["b", "a"], f([" b ", "A", "c", "a"], ["a", "b"]));
                Assert.Equal(["file", "image"], f(["FILE", "Image", "file"], ["file", "image"]));
                Assert.Empty(f([], ["a"]));
            });
        }
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M01.FilterAllowedTags));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M01.FilterAllowedTags);
}
