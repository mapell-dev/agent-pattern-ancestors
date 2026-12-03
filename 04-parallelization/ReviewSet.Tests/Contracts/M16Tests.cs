namespace ReviewSet.Tests.Contracts;

public class M16Tests
{
    private static void Check(Func<string, int> f)
    {
        foreach (var culture in new[] { "", "tr-TR" })
        {
            Support.WithCulture(culture, () =>
            {
                Assert.Equal(8, f("economy"));
                Assert.Equal(5, f("Standard"));
                Assert.Equal(2, f("EXPRESS"));
                Assert.Equal(1, f("OVERNIGHT"));
                Assert.Throws<ArgumentException>(() => f("drone"));
                Assert.Throws<ArgumentException>(() => f(""));
            });
        }
    }

    [Fact]
    public void Shown_meets_contract() => Check(Shown.M16.DeliveryDays);
}
