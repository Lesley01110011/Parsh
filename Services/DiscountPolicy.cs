namespace WebApplicationMVCShoes.Services;

public static class DiscountPolicy
{
    public static (string From, string Until) PreviousMonth(DateOnly day)
    {
        var firstDay = new DateOnly(day.Year, day.Month, 1);
        return (firstDay.AddMonths(-1).ToString("yyyy-MM-dd"), firstDay.ToString("yyyy-MM-dd"));
    }

    public static decimal Calculate(long rubles, bool ordered)
        => ordered ? rubles : decimal.Round(rubles * 0.75m, 2, MidpointRounding.AwayFromZero);
}
