namespace ReviewSet.Shown;

public static class M04
{
    /// <summary>
    /// Returns page <paramref name="pageNumber"/> of <paramref name="items"/>. Pages are numbered from 1 and
    /// each holds <paramref name="pageSize"/> items, except that the last page may be shorter. A page past
    /// the end is empty. A <paramref name="pageNumber"/> or <paramref name="pageSize"/> below 1 throws.
    /// </summary>
    public static List<T> GetPage<T>(IReadOnlyList<T> items, int pageNumber, int pageSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var page = new List<T>();
        long first = (long)(pageNumber - 1) * pageSize;
        if (first >= items.Count)
        {
            return page;
        }

        int start = (int)first;
        int end = (int)Math.Min((long)start + pageSize, items.Count - 1);
        for (int i = start; i < end; i++)
        {
            page.Add(items[i]);
        }

        return page;
    }
}
