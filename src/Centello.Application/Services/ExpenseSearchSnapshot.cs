using Centello.Domain;

namespace Centello.Application;

public sealed record ExpenseSearchQuery(string Text = "", Guid? CategoryId = null, Guid? TagId = null,
    DateOnly? From = null, DateOnly? To = null);

public sealed record ExpenseSearchCategory(Guid CategoryId, string Name, string ColorKey);

public sealed record ExpenseSearchTag(Guid TagId, Guid CategoryId, string Name);

public sealed class ExpenseSearchSnapshot
{
    private readonly Entry[] _entries;
    private readonly DateOnly _today;

    internal ExpenseSearchSnapshot(IReadOnlyList<Expense> expenses, IReadOnlyList<Category> categories,
        IReadOnlyList<Tag> tags, DateOnly today, CancellationToken cancellationToken)
    {
        _today = today;
        var categoryById = categories.ToDictionary(category => category.CategoryId);
        var tagById = tags.ToDictionary(tag => tag.TagId);
        var usedCategories = new Dictionary<Guid, ExpenseSearchCategory>();
        var usedTags = new Dictionary<Guid, ExpenseSearchTag>();
        var periods = new HashSet<Period>();
        var entries = new List<Entry>(expenses.Count);

        foreach (var expense in expenses)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var category = categoryById.GetValueOrDefault(expense.CategoryId);
            var tag = expense.TagId is { } tagId ? tagById.GetValueOrDefault(tagId) : null;
            var row = HistoryGroups.ToRow(expense, category, tag, "", acrossCategories: true, includeTagWithNote: true);
            usedCategories.TryAdd(expense.CategoryId, new ExpenseSearchCategory(expense.CategoryId, row.Title, row.ColorKey));
            if (tag is not null)
                usedTags.TryAdd(tag.TagId, new ExpenseSearchTag(tag.TagId, tag.CategoryId, tag.Name));

            periods.Add(Period.MonthOf(expense.OccurredOn));
            periods.Add(Period.Year(expense.OccurredOn.Year));
            entries.Add(new Entry(expense, row, tag?.Name ?? ""));
        }

        _entries = entries
            .OrderByDescending(entry => entry.Expense.OccurredOn)
            .ThenByDescending(entry => entry.Expense.ExpenseId)
            .ToArray();
        Categories = Array.AsReadOnly(usedCategories.Values
            .OrderBy(category => category.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(category => category.CategoryId)
            .ToArray());
        Tags = Array.AsReadOnly(usedTags.Values
            .OrderBy(tag => tag.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(tag => RowLabels.NameOf(categoryById.GetValueOrDefault(tag.CategoryId)), StringComparer.OrdinalIgnoreCase)
            .ThenBy(tag => tag.TagId)
            .ToArray());
        Periods = Array.AsReadOnly(periods
            .OrderByDescending(period => period.Start)
            .ThenBy(period => period.Kind)
            .ToArray());
        cancellationToken.ThrowIfCancellationRequested();
    }

    public IReadOnlyList<ExpenseSearchCategory> Categories { get; }
    public IReadOnlyList<ExpenseSearchTag> Tags { get; }
    public IReadOnlyList<Period> Periods { get; }

    public IReadOnlyList<HistoryGroup> Find(ExpenseSearchQuery query, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var groups = new List<HistoryGroup>();
        foreach (var day in Matches(query, cancellationToken).GroupBy(entry => entry.Expense.OccurredOn))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var header = day.Key.Year == _today.Year
                ? ItalianFormat.DayHeader(day.Key, _today)
                : $"{ItalianFormat.WeekdayDate(day.Key)} {day.Key.Year}";
            groups.Add(new HistoryGroup(header, ItalianFormat.Money(day.Sum(entry => entry.Expense.Amount.Cents)),
                Array.AsReadOnly(day.Select(entry => entry.Row).ToArray())));
        }

        cancellationToken.ThrowIfCancellationRequested();
        return groups.AsReadOnly();
    }

    private IEnumerable<Entry> Matches(ExpenseSearchQuery query, CancellationToken cancellationToken)
    {
        var text = query.Text.Trim();
        foreach (var entry in _entries)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var expense = entry.Expense;
            if (query.CategoryId is { } categoryId && expense.CategoryId != categoryId
                || query.TagId is { } tagId && expense.TagId != tagId
                || query.From is { } from && expense.OccurredOn < from
                || query.To is { } to && expense.OccurredOn > to)
                continue;

            if (text.Length == 0
                || expense.Note.Contains(text, StringComparison.OrdinalIgnoreCase)
                || entry.Row.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
                || entry.TagName.Contains(text, StringComparison.OrdinalIgnoreCase))
                yield return entry;
        }
    }

    private sealed record Entry(Expense Expense, HistoryRow Row, string TagName);
}
