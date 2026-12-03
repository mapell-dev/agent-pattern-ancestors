namespace ReviewSet.Shown;

public static class M18
{
    /// <summary>
    /// Masks a card number for display: every ASCII digit (0-9) except the last four becomes '*'. Other
    /// characters, such as spaces and hyphens, stay where they are. A number with four digits or fewer is
    /// returned unchanged.
    /// </summary>
    public static string MaskCardNumber(string number)
    {
        int digits = number.Count(char.IsAsciiDigit);
        if (digits <= 4)
        {
            return number;
        }

        var masked = new StringBuilder(number.Length);
        int seen = 0;
        foreach (char c in number)
        {
            if (char.IsAsciiDigit(c))
            {
                seen++;
                masked.Append(seen <= digits - 4 ? '*' : c);
            }
            else
            {
                masked.Append(c);
            }
        }

        return masked.ToString();
    }
}
