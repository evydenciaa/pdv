namespace PdvLive.Core;
public sealed record Quote(int Entitled, int Extras, long AdditionalCents, long DueCents);
public static class Pricing
{
    public static Quote Calculate(int selected, int package, int bonus, int courtesy, int prior, long remaining, long unit)
    {
        if (selected < 0 || package < 0 || bonus < 0 || courtesy < 0 || prior < 0 || remaining < 0 || unit <= 0)
            throw new ArgumentOutOfRangeException(nameof(selected), "Invalid or unconfirmed commercial input");
        checked {
            int quota = package + bonus + courtesy + prior;
            int extra = Math.Max(0, selected - quota);
            long additional = extra * unit;
            return new(quota, extra, additional, remaining + additional);
        }
    }
    public static long[] Split(long amount, int count)
    {
        if (count < 1 || count > 12 || amount < count) throw new ArgumentOutOfRangeException(nameof(count));
        long baseValue = amount / count, rest = amount % count;
        return Enumerable.Range(0, count).Select(i => baseValue + (i >= count - rest ? 1 : 0)).ToArray();
    }
    public static int[] Options(long due, long card, long minimum, bool normalCredit, bool specialAuthorized)
    {
        if (due < 0 || card < 0 || card > due || minimum < 0) throw new ArgumentOutOfRangeException(nameof(due));
        int[] candidates = due > 100000 && specialAuthorized ? [1,2,3,6] : normalCredit ? [1,2,3] : [1];
        return candidates.Where(n => card >= n && (n == 1 || card / n >= Math.Max(1, minimum))).ToArray();
    }
}
