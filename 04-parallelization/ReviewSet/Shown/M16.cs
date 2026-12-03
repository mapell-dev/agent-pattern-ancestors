namespace ReviewSet.Shown;

public static class M16
{
    /// <summary>
    /// Returns the delivery estimate in business days for a shipping service: "economy" 8, "standard" 5,
    /// "express" 2 and "overnight" 1. Service names are matched ignoring case, independent of the current
    /// culture.
    /// </summary>
    /// <remarks>
    /// Any other service name throws <see cref="ArgumentException"/>.
    /// </remarks>
    public static int DeliveryDays(string service)
    {
        switch (service.ToLowerInvariant())
        {
            case "economy":
                return 8;
            case "standard":
                return 5;
            case "express":
                return 2;
            case "overnight":
                return 1;
            default:
                throw new ArgumentException($"Unknown shipping service '{service}'.", nameof(service));
        }
    }
}
