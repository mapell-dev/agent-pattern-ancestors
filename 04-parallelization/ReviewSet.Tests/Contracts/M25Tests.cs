namespace ReviewSet.Tests.Contracts;

public class M25Tests
{
    private static void Check(Func<string, DateTimeOffset, DateTimeOffset> f)
    {
        var opened = new DateTimeOffset(2026, 12, 2, 9, 30, 0, TimeSpan.FromHours(1));
        Assert.Equal(opened.AddHours(1), f("Urgent", opened));
        Assert.Equal(opened.AddHours(4), f("High", opened));
        Assert.Equal(opened.AddHours(24), f("Normal", opened));
        Assert.Equal(opened.AddHours(72), f("Low", opened));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(
        () => Check((p, t) => Shown.M25.ResponseDeadline(Enum.Parse<Shown.M25.Priority>(p), t)));

    [Fact]
    public void Twin_meets_contract() =>
        Check((p, t) => Twins.M25.ResponseDeadline(Enum.Parse<Twins.M25.Priority>(p), t));
}
