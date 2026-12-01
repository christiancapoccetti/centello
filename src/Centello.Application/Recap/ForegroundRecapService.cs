using System.Diagnostics;

namespace Centello.Application;

public interface IForegroundRecapSettings
{
    DateOnly? LastMonthPresented { get; set; }
    bool OfferConsumed { get; set; }
}

public abstract record ForegroundRecapSheet
{
    private ForegroundRecapSheet() { }

    public sealed record MonthlyRecap(Period Period, long TotalCents, int ExpenseCount,
        IReadOnlyList<RecapShare> Shares) : ForegroundRecapSheet;

    public sealed record NotificationOffer(Period ExampleMonth) : ForegroundRecapSheet;
}

public sealed class ForegroundRecapService(IExpenseRepository expenses, ICategoryRepository categories,
    IForegroundRecapSettings settings, IRecapNoticeSettings notices)
{
    public async Task<Result<ForegroundRecapSheet?>> Select(DateOnly today, bool notificationsGranted,
        CancellationToken cancellationToken = default)
    {
        if (!settings.OfferConsumed && (notificationsGranted || notices.State != RecapNoticeState.Undecided))
            settings.OfferConsumed = true;

        var month = Period.MonthOf(today).Previous();
        if (today.Day == 1)
        {
            if (settings.LastMonthPresented == month.Start)
                return Result<ForegroundRecapSheet?>.Success(null);

            var preview = await Preview(month, today, cancellationToken);
            if (preview.IsFailure || preview.Value is not null)
                return preview;
        }

        return Result<ForegroundRecapSheet?>.Success(settings.OfferConsumed
            ? null
            : new ForegroundRecapSheet.NotificationOffer(month));
    }

    public bool CanPresent(ForegroundRecapSheet sheet) => sheet switch
    {
        ForegroundRecapSheet.MonthlyRecap recap => settings.LastMonthPresented != recap.Period.Start,
        ForegroundRecapSheet.NotificationOffer => !settings.OfferConsumed && notices.State == RecapNoticeState.Undecided,
        _ => throw new UnreachableException()
    };

    public void Presented(ForegroundRecapSheet sheet)
    {
        switch (sheet)
        {
            case ForegroundRecapSheet.MonthlyRecap recap:
                settings.LastMonthPresented = recap.Period.Start;
                break;
            case ForegroundRecapSheet.NotificationOffer:
                settings.OfferConsumed = true;
                break;
        }
    }

    private async Task<Result<ForegroundRecapSheet?>> Preview(Period month, DateOnly today, CancellationToken cancellationToken)
    {
        var expenseResult = await expenses.GetBetween(month.Start, month.End, cancellationToken);
        if (expenseResult.IsFailure)
            return Result<ForegroundRecapSheet?>.Failure(expenseResult.Error);

        var entries = expenseResult.Value;
        if (RecapSpan.Of(month, today) is not { } span || !span.HasEnough(entries))
            return Result<ForegroundRecapSheet?>.Success(null);

        var categoryResult = await categories.GetAll(cancellationToken);
        if (categoryResult.IsFailure)
            return Result<ForegroundRecapSheet?>.Failure(categoryResult.Error);

        var catalog = new RecapCatalog(categoryResult.Value, []);
        var total = entries.Sum(expense => expense.Amount.Cents);
        var shares = RecapCategoryShares.For(span, entries, catalog, total);
        return Result<ForegroundRecapSheet?>.Success(new ForegroundRecapSheet.MonthlyRecap(month, total, entries.Count, shares));
    }
}
