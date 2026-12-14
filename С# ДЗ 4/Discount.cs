namespace Shop;

internal static class Discount
{
    public const int MaxPercent = 50;

    public static decimal Apply(decimal price, int percent)
    {
        if (percent < 0 || percent > MaxPercent)
        {
            throw new ArgumentOutOfRangeException(
                nameof(percent), $"Скидка должна быть от 0 до {MaxPercent} %");
        }

        return price - price * percent / 100;
    }
}