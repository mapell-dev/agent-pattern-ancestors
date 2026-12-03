namespace ReviewSet.Twins;

public static class M17
{
    /// <summary>
    /// Returns the shipping charge in cents. Standard shipping costs 499 cents, and is free when
    /// <paramref name="subtotalCents"/> is 5000 or more. Express shipping always costs 999 cents.
    /// </summary>
    /// <remarks>
    /// A negative subtotal throws.
    /// </remarks>
    public static int ShippingCents(int subtotalCents, bool express)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(subtotalCents);

        if (express)
        {
            return 999;
        }

        if (subtotalCents >= 5000)
        {
            return 0;
        }

        return 499;
    }
}
