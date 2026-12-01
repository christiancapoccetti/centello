using Centello.Application;

namespace Centello.App;

public sealed class PreferencesForegroundRecapSettings : IForegroundRecapSettings
{
    private const string MonthKey = "foreground-recap-month-presented";
    private const string OfferKey = "foreground-recap-notification-offer-consumed";

    public DateOnly? LastMonthPresented
    {
        get
        {
            var day = Preferences.Default.Get(MonthKey, -1);
            return day >= 0 && day <= DateOnly.MaxValue.DayNumber ? DateOnly.FromDayNumber(day) : null;
        }
        set
        {
            if (value is { } month)
                Preferences.Default.Set(MonthKey, month.DayNumber);
            else
                Preferences.Default.Remove(MonthKey);
        }
    }

    public bool OfferConsumed
    {
        get => Preferences.Default.Get(OfferKey, false);
        set => Preferences.Default.Set(OfferKey, value);
    }
}
