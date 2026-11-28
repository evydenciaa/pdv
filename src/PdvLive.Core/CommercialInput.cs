using System.Globalization;
namespace PdvLive.Core;
public static class CommercialInput
{
    private static readonly CultureInfo Br = CultureInfo.GetCultureInfo("pt-BR");
    public static bool TryMoney(string text, out long cents)
    {
        cents = 0;
        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, Br, out decimal amount)
            || amount < 0 || amount > long.MaxValue / 100m) return false;
        decimal scaled = amount * 100m;
        if (scaled != decimal.Truncate(scaled)) return false;
        cents = (long)scaled; return true;
    }
    public static string Money(long cents) => (cents / 100m).ToString("C", Br);
    public static string InstallmentLabel(long amount, int count)
    {
        long[] split = Pricing.Split(amount, count);
        return string.Join(" + ", split.GroupBy(x => x).Select(g => $"{g.Count()}x {Money(g.Key)}"));
    }
}