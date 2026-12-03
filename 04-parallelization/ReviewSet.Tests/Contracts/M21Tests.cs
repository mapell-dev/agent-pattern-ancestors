namespace ReviewSet.Tests.Contracts;

public class M21Tests
{
    private static void Check(Func<List<string>, List<string>> f)
    {
        List<string> addresses = [" A@x.com ", "a@x.com", "", "  ", "b@Y.com"];
        var copy = addresses.ToList();
        Assert.Equal(["a@x.com", "b@y.com"], f(addresses));
        Assert.Equal(copy, addresses);
        Assert.Empty(f([]));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M21.NormalizeAddresses));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M21.NormalizeAddresses);
}
