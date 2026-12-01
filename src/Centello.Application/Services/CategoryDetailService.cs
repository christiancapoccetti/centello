using Centello.Domain;

namespace Centello.Application;

/// <summary>One tag filter chip. <see cref="Filter"/> is what to pass back to <see cref="CategoryDetailService.Get"/>
/// when the chip is tapped.</summary>
public sealed record TagChip(TagFilter Filter, string Label, bool IsSelected);

/// <summary>Everything the page of one category shows for one period, ready to bind. Strings are Italian.</summary>
public sealed record CategoryDetail(
    Guid CategoryId,
    string Name,
    string IconKey,
    string ColorKey,
    Period Period,
    HomeNavigation Navigation,
    string Total,                       // "128,50" (the page draws "€")
    BudgetSummary? Budget,
    bool IsOverBudget,
    IReadOnlyList<SpendBar> Bars,       // days of the month, or 12 months
    IReadOnlyList<TagChip> Tags,        // "Tutti", the tags with spending, "Senza tag" when there is untagged spending
    IReadOnlyList<HistoryGroup> Groups,
    string EmptyText)
{
    public string SelectedTagLabel => Tags.FirstOrDefault(chip => chip.IsSelected && chip.Filter != TagFilter.All)?.Label ?? "";
    public string TotalCaption => SelectedTagLabel is { Length: > 0 } label ? $"Totale · {label}" : "";
    public bool HasTagFilter => SelectedTagLabel.HasValue();
    public bool HasTagChips => HasTagFilter || Tags.Any(chip => chip.Filter is TagFilter.SingleTag);
    public bool HasBudget => Budget is not null;
    public bool HasGroups => Groups.Count > 0;
    public bool HasNoGroups => Groups.Count == 0;
}

public sealed class CategoryDetailService(ICategoryRepository categories, ITagRepository tags,
    IExpenseRepository expenses, Func<DateOnly>? today = null)
{
    private readonly Func<DateOnly> _today = today ?? (() => DateOnly.FromDateTime(DateTime.Today));

    public async Task<Result<CategoryDetail>> Get(Guid categoryId, Period period, TagFilter tag,
        CancellationToken cancellationToken = default)
    {
        // The reads are awaited one after the other: the repositories share a scoped DbContext, which never allows
        // two operations at once.
        var categoryResult = await categories.Get(categoryId, cancellationToken);
        if (categoryResult.IsFailure)
            return Result<CategoryDetail>.Failure(categoryResult.Error);

        if (categoryResult.Value is not { } category)
            return Result<CategoryDetail>.Failure(ApplicationErrors.CategoryNotFound);

        var tagResult = await tags.GetByCategory(categoryId, cancellationToken);
        if (tagResult.IsFailure)
            return Result<CategoryDetail>.Failure(tagResult.Error);

        var expenseResult = await expenses.GetByCategoryBetween(categoryId, period.Start, period.End, cancellationToken);
        if (expenseResult.IsFailure)
            return Result<CategoryDetail>.Failure(expenseResult.Error);

        return Result<CategoryDetail>.Success(
            Build(category, period, _today(), tag, tagResult.Value, expenseResult.Value));
    }

    private static CategoryDetail Build(Category category, Period period, DateOnly today, TagFilter selected,
        IReadOnlyList<Tag> tags, IReadOnlyList<Expense> categoryExpenses)
    {
        var matchingExpenses = categoryExpenses
            .Where(expense => selected.Matches(expense.TagId))
            .ToList();
        var spent = matchingExpenses.Sum(expense => expense.Amount.Cents);
        var budget = selected == TagFilter.All ? PeriodBudget.Of(period, category.MonthlyBudget) : null;
        var buckets = SpendBuckets.Of(period, today, matchingExpenses);
        return new CategoryDetail(category.CategoryId, category.Name, CategoryIcons.Resolve(category.Icon).Key,
            CategoryPalette.Resolve(category.Color).Key, period, HomeNavigation.For(period, today),
            ItalianFormat.Amount(spent), Summarize(spent, budget), spent > budget,
            buckets.Bars(buckets.Scale()), Chips(selected, tags, categoryExpenses),
            // The page is the category: a row that named it again would say nothing.
            HistoryGroups.Build(period, today, matchingExpenses, [category], tags, acrossCategories: false),
            HistoryGroups.EmptyText(period, category.Name, selected, tags));
    }

    private static BudgetSummary? Summarize(long spent, long? budget)
    {
        if (budget is not { } total)
            return null;

        return spent > total
            ? new BudgetSummary("Hai superato il budget di ", ItalianFormat.Money(spent - total), $" su {ItalianFormat.Budget(total)}")
            : new BudgetSummary("Ne restano ", ItalianFormat.Money(total - spent), $" su {ItalianFormat.Budget(total)}");
    }

    // Tags with spending in the period, largest first, between "Tutti" and "Senza tag". The selected tag stays even
    // when it has none, or is archived, so the row always shows what filters the list.
    private static IReadOnlyList<TagChip> Chips(TagFilter selected, IReadOnlyList<Tag> tags,
        IReadOnlyList<Expense> categoryExpenses)
    {
        var spentByTag = categoryExpenses
            .Where(expense => expense.TagId.HasValue)
            .GroupBy(expense => expense.TagId!.Value)
            .ToDictionary(group => group.Key, group => group.Sum(expense => expense.Amount.Cents));
        var tagChips = tags
            .Select(tag => (Tag: tag, Filter: TagFilter.Tag(tag.TagId), Spent: spentByTag.GetValueOrDefault(tag.TagId)))
            .Where(item => item.Filter == selected || !item.Tag.IsArchived && item.Spent > 0)
            .OrderByDescending(item => item.Spent)
            .ThenBy(item => item.Tag.Name)
            .Select(item => new TagChip(item.Filter, item.Tag.Name, item.Filter == selected));
        List<TagChip> chips = [new TagChip(TagFilter.All, "Tutti", selected == TagFilter.All), .. tagChips];
        if (selected == TagFilter.Untagged || categoryExpenses.Any(expense => !expense.TagId.HasValue))
            chips.Add(new TagChip(TagFilter.Untagged, "Senza tag", selected == TagFilter.Untagged));

        return chips;
    }
}
