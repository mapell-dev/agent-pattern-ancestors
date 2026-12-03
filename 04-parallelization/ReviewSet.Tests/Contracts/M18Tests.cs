namespace ReviewSet.Tests.Contracts;

public class M18Tests
{
    private static void Check(Func<string, string> f)
    {
        Assert.Equal("**** **** **** 1234", f("4111 1111 1111 1234"));
        Assert.Equal("*2-34-5", f("12-34-5"));
        Assert.Equal("1234", f("1234"));
        Assert.Equal("12 3", f("12 3"));
        Assert.Equal("", f(""));
    }

    [Fact]
    public void Shown_meets_contract() => Check(Shown.M18.MaskCardNumber);
}
