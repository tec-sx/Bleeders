namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>Writes the small numbers of tiers and stages as Roman numerals: 1 is I, 2 is II, 3 is III.</summary>
public static class RomanNumerals
{
    private static readonly string[] Numerals = ["I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X"];

    public static string Of(int number)
    {
        if (number < 1 || number > Numerals.Length)
        {
            return number.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        return Numerals[number - 1];
    }
}
