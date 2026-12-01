using Centello.Domain;

namespace Centello.Application.Tests;

public sealed class ForegroundRecapService_should_expected_behavior
{
    private static readonly DateOnly DecemberFirst = new(2026, 12, 1);
    private static readonly Period November = Period.Month(2026, 11);

    [Theory]
    [InlineData(2026, 12, 2026, 11)]
    [InlineData(2027, 1, 2026, 12)]
    public async Task Should_preview_the_closed_month_on_the_first_even_before_the_notification_time(
        int year, int month, int previousYear, int previousMonth)
    {
        var world = new RecapWorld();
        var groceries = world.Category("Alimentari", "mint");
        var fuel = world.Category("Carburante", "iris", archived: true);
        world.SpendInMonth(groceries, previousYear, previousMonth, 75_000, 6);
        world.SpendInMonth(fuel, previousYear, previousMonth, 25_000, 4);
        world.Spend(groceries, 90_000, new DateOnly(year, month, 1));
        world.Spend(groceries, 80_000, new DateOnly(previousYear - 1, previousMonth, 1));

        var firstBeforeNine = new DateTime(year, month, 1, 1, 0, 0);
        var result = await Service(world).Select(DateOnly.FromDateTime(firstBeforeNine), notificationsGranted: false);

        var sheet = Assert.IsType<ForegroundRecapSheet.MonthlyRecap>(result.Value);
        Assert.Equal(Period.Month(previousYear, previousMonth), sheet.Period);
        Assert.Equal(100_000, sheet.TotalCents);
        Assert.Equal(10, sheet.ExpenseCount);
        Assert.Collection(sheet.Shares,
            first => Assert.Equal(new RecapShare(new RecapCategory(groceries.CategoryId, "Alimentari", "more", "mint"),
                0.75, "750,00 €", "75%"), first),
            second => Assert.Equal(new RecapShare(new RecapCategory(fuel.CategoryId, "Carburante", "more", "iris"),
                0.25, "250,00 €", "25%"), second));
    }

    [Fact]
    public async Task Should_offer_notifications_when_the_month_has_too_few_expenses()
    {
        var world = new RecapWorld();
        world.SpendInMonth(world.Category("Alimentari", "mint"), 2026, 11, 90_000, 9);
        world.Categories.Failure = new Error("Test.Categories", "categories");

        var sheet = (await Service(world).Select(DecemberFirst, notificationsGranted: false)).Value;

        Assert.Equal(new ForegroundRecapSheet.NotificationOffer(November), sheet);
    }

    [Fact]
    public async Task Should_offer_notifications_when_the_expenses_cover_too_few_days()
    {
        var world = new RecapWorld();
        var food = world.Category("Alimentari", "mint");
        for (var index = 0; index < 12; index++)
            world.Spend(food, 5_000, November.Start.AddDays(index % 4));

        var sheet = (await Service(world).Select(DecemberFirst, notificationsGranted: false)).Value;

        Assert.IsType<ForegroundRecapSheet.NotificationOffer>(sheet);
    }

    [Fact]
    public async Task Should_count_only_the_requested_month_when_matching_recap_eligibility()
    {
        var world = new RecapWorld();
        var groceries = world.Category("Alimentari", "mint");
        world.SpendInMonth(groceries, 2026, 11, 90_000, 9);
        world.SpendInMonth(groceries, 2026, 10, 90_000, 9);
        var repository = new RangeRecordingExpenses(world.Expenses);
        var settings = new MemorySettings();
        var service = new ForegroundRecapService(repository, world.Categories, settings, NoticeSettings());

        var sheet = (await service.Select(DecemberFirst, notificationsGranted: false)).Value;

        Assert.IsType<ForegroundRecapSheet.NotificationOffer>(sheet);
        Assert.Equal((new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30)), Assert.Single(repository.Requests));
    }

    [Fact]
    public async Task Should_only_reserve_the_day_after_display_and_offer_notifications_at_a_later_opening()
    {
        var world = EligibleMonth();
        var settings = new MemorySettings();
        var first = Service(world, settings);

        var preview = Assert.IsType<ForegroundRecapSheet.MonthlyRecap>(
            (await first.Select(DecemberFirst, notificationsGranted: false)).Value);
        Assert.Null(settings.LastMonthPresented);
        Assert.IsType<ForegroundRecapSheet.MonthlyRecap>(
            (await Service(world, settings).Select(DecemberFirst, notificationsGranted: false)).Value);
        first.Presented(preview);

        var reopened = Service(world, settings);
        Assert.Equal(November.Start, settings.LastMonthPresented);
        Assert.False(reopened.CanPresent(preview));
        Assert.Null((await reopened.Select(DecemberFirst, notificationsGranted: false)).Value);
        Assert.False(settings.OfferConsumed);
        Assert.Equal(new ForegroundRecapSheet.NotificationOffer(November),
            (await reopened.Select(DecemberFirst.AddDays(19), notificationsGranted: false)).Value);
    }

    [Fact]
    public async Task Should_offer_only_once_even_when_the_person_does_not_change_their_preference()
    {
        var world = new RecapWorld();
        var settings = new MemorySettings();
        var service = Service(world, settings);

        var offer = Assert.IsType<ForegroundRecapSheet.NotificationOffer>(
            (await service.Select(DecemberFirst.AddDays(1), notificationsGranted: false)).Value);
        Assert.False(settings.OfferConsumed);
        service.Presented(offer);

        var reopened = Service(world, settings);
        Assert.False(reopened.CanPresent(offer));
        Assert.Null((await reopened.Select(DecemberFirst.AddDays(2), notificationsGranted: false)).Value);
    }

    [Theory]
    [InlineData(RecapNoticeState.On, false)]
    [InlineData(RecapNoticeState.Off, false)]
    [InlineData(RecapNoticeState.Undecided, true)]
    public async Task Should_finish_the_offer_if_permission_is_granted_or_a_preference_already_exists(
        RecapNoticeState noticeState, bool notificationsGranted)
    {
        var settings = new MemorySettings();
        var service = Service(new RecapWorld(), settings, NoticeSettings(noticeState));

        Assert.Null((await service.Select(DecemberFirst.AddDays(1), notificationsGranted)).Value);
        Assert.True(settings.OfferConsumed);
        Assert.Null((await Service(new RecapWorld(), settings)
            .Select(DecemberFirst.AddDays(2), notificationsGranted: false)).Value);
    }

    [Fact]
    public async Task Should_keep_a_failed_preview_available_to_retry_without_consuming_the_offer()
    {
        var world = EligibleMonth();
        var settings = new MemorySettings();
        var service = Service(world, settings);
        var failure = new Error("Test.Expenses", "expenses");
        world.Expenses.Failure = failure;

        Assert.Equal(failure, (await service.Select(DecemberFirst, notificationsGranted: false)).Error);
        Assert.Null(settings.LastMonthPresented);
        Assert.False(settings.OfferConsumed);

        world.Expenses.Failure = null;
        Assert.IsType<ForegroundRecapSheet.MonthlyRecap>(
            (await service.Select(DecemberFirst, notificationsGranted: false)).Value);
    }

    [Fact]
    public async Task Should_keep_a_failed_category_lookup_available_to_retry()
    {
        var world = EligibleMonth();
        var service = Service(world);
        var failure = new Error("Test.Categories", "categories");
        world.Categories.Failure = failure;

        Assert.Equal(failure, (await service.Select(DecemberFirst, notificationsGranted: false)).Error);
        world.Categories.Failure = null;
        Assert.IsType<ForegroundRecapSheet.MonthlyRecap>(
            (await service.Select(DecemberFirst, notificationsGranted: false)).Value);
    }

    [Fact]
    public async Task Should_preview_a_newly_closed_month_even_after_consuming_the_offer()
    {
        var world = EligibleMonth();
        var settings = new MemorySettings { LastMonthPresented = new DateOnly(2026, 10, 1), OfferConsumed = true };

        var sheet = Assert.IsType<ForegroundRecapSheet.MonthlyRecap>(
            (await Service(world, settings).Select(DecemberFirst, notificationsGranted: false)).Value);

        Assert.Equal(November, sheet.Period);
    }

    private static ForegroundRecapService Service(RecapWorld world, MemorySettings? settings = null,
        IRecapNoticeSettings? notices = null) =>
        new(world.Expenses, world.Categories, settings ?? new MemorySettings(), notices ?? NoticeSettings());

    private static FakeRecapNoticeSettings NoticeSettings(RecapNoticeState state = RecapNoticeState.Undecided) =>
        new() { State = state };

    private static RecapWorld EligibleMonth()
    {
        var world = new RecapWorld();
        world.SpendInMonth(world.Category("Alimentari", "mint"), 2026, 11, 100_000, 10);
        return world;
    }

    private sealed class MemorySettings : IForegroundRecapSettings
    {
        public DateOnly? LastMonthPresented { get; set; }
        public bool OfferConsumed { get; set; }
    }

    private sealed class RangeRecordingExpenses(FakeExpenseRepository inner) : IExpenseRepository
    {
        public List<(DateOnly From, DateOnly To)> Requests { get; } = [];

        public Task<Result<IReadOnlyList<Expense>>> GetBetween(DateOnly from, DateOnly to,
            CancellationToken cancellationToken = default)
        {
            Requests.Add((from, to));
            return inner.GetBetween(from, to, cancellationToken);
        }

        public Task<Result> Add(Expense expense, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<Result<Expense?>> Get(Guid expenseId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<Result<IReadOnlyList<Expense>>> GetByCategoryBetween(Guid categoryId, DateOnly from,
            DateOnly to, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task<Result> Update(Expense expense, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<Result> Delete(Guid expenseId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
