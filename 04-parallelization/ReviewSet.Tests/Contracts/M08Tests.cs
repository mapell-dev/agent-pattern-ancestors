namespace ReviewSet.Tests.Contracts;

public class M08Tests
{
    private static void Check(Func<DateOnly, DateOnly, int> f)
    {
        var origin = new DateOnly(2026, 11, 30);
        for (int s = 0; s < 7; s++)
        {
            var start = origin.AddDays(s);
            for (int length = -3; length <= 400; length++)
            {
                var end = start.AddDays(length);
                int expected = 0;
                for (var d = start; d < end; d = d.AddDays(1))
                {
                    if (d.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday)
                    {
                        expected++;
                    }
                }

                Assert.Equal(expected, f(start, end));
            }
        }
    }

    [Fact]
    public void Shown_meets_contract() => Check(Shown.M08.WorkingDaysBetween);
}
