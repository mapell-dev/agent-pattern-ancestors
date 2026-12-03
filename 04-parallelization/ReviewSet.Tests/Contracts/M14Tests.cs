namespace ReviewSet.Tests.Contracts;

public class M14Tests
{
    private static void Check(Func<List<(string Name, int Score)>, int, List<(string Name, int Score)>> f)
    {
        List<(string Name, int Score)> entries = [("a", 3), ("b", 9), ("c", 3), ("d", 5)];
        var copy = entries.ToList();
        Assert.Equal([("b", 9), ("d", 5)], f(entries, 2));
        Assert.Equal([("b", 9), ("d", 5), ("a", 3), ("c", 3)], f(entries, 10));
        Assert.Empty(f(entries, 0));
        Assert.Equal(copy, entries);
        Assert.ThrowsAny<ArgumentException>(() => f(entries, -1));
    }

    [Fact]
    public void Shown_meets_contract() => Check(Shown.M14.TopScores);
}
