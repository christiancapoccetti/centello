using Centello.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Centello.App.ViewModels;

/// <summary>One group of an expense list in the shape a grouped list takes: the rows, with the texts of their header.</summary>
public sealed class ExpenseGroup(HistoryGroup group) : List<HistoryRow>(group.Rows)
{
    public string Label { get; } = group.Label;
    public string Total { get; } = group.Total;

    /// <summary>True when both lists show the same rows under the same headers. A list that did not change is left
    /// alone, so coming back from an expense keeps the place it was opened from.</summary>
    public static bool Same(IReadOnlyList<ExpenseGroup> first, IReadOnlyList<HistoryGroup> second) =>
        first.Count == second.Count && first
            .Zip(second)
            .All(pair => pair.First.Label == pair.Second.Label
                && pair.First.Total == pair.Second.Total
                && pair.First.SequenceEqual(pair.Second.Rows));
}

public enum ExpenseChipKind
{
    Category,
    Tag,
    Period
}

public sealed record ExpenseFilterChip(Guid? CategoryId, string Name, string ColorKey, bool IsSelected,
    ExpenseChipKind Kind = ExpenseChipKind.Category)
{
    public string TrailingGlyph => Kind == ExpenseChipKind.Category ? "" : MaterialSymbols.ExpandMore;
}

public sealed class ExpensesViewModel(IServiceScopeFactory scopeFactory) : ObservableObject
{
    private Period? _period;
    private Guid? _categoryId;
    private ExpenseHistory? _history;
    private IReadOnlyList<ExpenseGroup> _groups = [];
    private IReadOnlyList<ExpenseFilterChip> _chips = [];
    private SearchSelection _selection = new();
    private ExpenseSearchSnapshot? _snapshot;
    private CancellationTokenSource? _searchLoad;
    private CancellationTokenSource? _searchRun;
    private bool _hasSearchResults;
    private string _errorMessage = "";

    public ExpenseHistory? History
    {
        get => _history;
        private set
        {
            if (!SetProperty(ref _history, value))
                return;

            OnPropertyChanged(nameof(HasGroups));
            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(HasFilter));
            OnPropertyChanged(nameof(EmptyText));
        }
    }
    public IReadOnlyList<ExpenseGroup> Groups
    {
        get => _groups;
        private set
        {
            if (!SetProperty(ref _groups, value))
                return;

            OnPropertyChanged(nameof(HasGroups));
            OnPropertyChanged(nameof(IsEmpty));
        }
    }

    public IReadOnlyList<ExpenseFilterChip> Chips { get => _chips; private set => SetProperty(ref _chips, value); }
    public bool IsSearch { get; private set; }
    public bool IsMonthly => !IsSearch;
    public string EmptyText => IsSearch ? "Nessuna spesa trovata" : History?.EmptyText ?? "";
    public bool HasGroups => IsSearch ? Groups.Count > 0 : History is { HasGroups: true };
    public bool IsEmpty => IsSearch ? _hasSearchResults && Groups.Count == 0 : History is { HasNoGroups: true };
    public bool HasFilter => _categoryId.HasValue;
    public string ErrorMessage { get => _errorMessage; private set => SetProperty(ref _errorMessage, value); }

    public IReadOnlyList<Period> SearchPeriods => _snapshot?.Periods ?? [];
    public IReadOnlyList<ExpenseSearchTag> SearchTags => _snapshot?.Tags
        .Where(tag => _selection.Category is null || tag.CategoryId == _selection.Category.CategoryId)
        .ToArray() ?? [];

    public void Initialize(Period period, Guid? categoryId, bool isSearch = false)
    {
        _period = period;
        _categoryId = categoryId;
        IsSearch = isSearch;
        OnPropertyChanged(nameof(IsSearch));
        OnPropertyChanged(nameof(IsMonthly));
        OnPropertyChanged(nameof(EmptyText));
    }

    public Task Load() => IsSearch ? LoadSearch() : Show(_period, _categoryId);

    public Task ShowPrevious() => Show(History?.Navigation.Previous, _categoryId);

    public Task ShowNext() => Show(History?.Navigation.Next, _categoryId);

    public Task Filter(Guid? categoryId)
    {
        if (!IsSearch)
            return Show(_period, categoryId);

        var category = _snapshot?.Categories.FirstOrDefault(choice => choice.CategoryId == categoryId);
        var tag = category is null || _selection.Tag?.CategoryId == category.CategoryId ? _selection.Tag : null;
        return ChangeFilters(_selection with { Category = category, Tag = tag });
    }

    public Task FilterTag(Guid? tagId) =>
        ChangeFilters(_selection with { Tag = SearchTags.FirstOrDefault(tag => tag.TagId == tagId) });

    public Task FilterPeriod(Period? period) => ChangeFilters(_selection with { Period = period });

    public Task Search(string text)
    {
        _selection = _selection with { Text = text };
        return FindSearchResults();
    }

    public void CancelSearch()
    {
        _searchLoad?.Cancel();
        _searchRun?.Cancel();
    }

    public string TagLabel(ExpenseSearchTag tag)
    {
        var category = _snapshot?.Categories.FirstOrDefault(choice => choice.CategoryId == tag.CategoryId);
        return category is null ? tag.Name : $"{tag.Name} · {category.Name}";
    }

    private Task ChangeFilters(SearchSelection selection)
    {
        if (_snapshot is null)
            return Task.CompletedTask;

        _selection = selection;
        ShowSearchChips();
        return FindSearchResults();
    }

    private async Task LoadSearch()
    {
        CancelSearch();
        _snapshot = null;
        using var request = new CancellationTokenSource();
        _searchLoad = request;
        ErrorMessage = "";

        try
        {
            var result = await Task.Run(async () =>
            {
                using var scope = scopeFactory.CreateScope();
                return await scope.ServiceProvider.GetRequiredService<ExpenseSearchService>().Load(request.Token);
            }, request.Token);
            request.Token.ThrowIfCancellationRequested();

            if (result.IsFailure)
            {
                _hasSearchResults = false;
                ShowGroups([]);
                Chips = [];
                OnPropertyChanged(nameof(IsEmpty));
                ErrorMessage = result.Error.Message;
                return;
            }

            _snapshot = result.Value;
            _selection = _selection with
            {
                Category = _snapshot.Categories.FirstOrDefault(category => category.CategoryId == _selection.Category?.CategoryId) ?? _selection.Category,
                Tag = _snapshot.Tags.FirstOrDefault(tag => tag.TagId == _selection.Tag?.TagId) ?? _selection.Tag
            };
            ShowSearchChips();
            await FindSearchResults();
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
        }
        finally
        {
            if (ReferenceEquals(_searchLoad, request))
                _searchLoad = null;
        }
    }

    private async Task FindSearchResults()
    {
        if (_snapshot is not { } snapshot)
            return;

        _searchRun?.Cancel();
        using var request = new CancellationTokenSource();
        _searchRun = request;

        try
        {
            var query = new ExpenseSearchQuery(_selection.Text, _selection.Category?.CategoryId, _selection.Tag?.TagId,
                _selection.Period?.Start, _selection.Period?.End);
            var groups = await Task.Run(() => snapshot.Find(query, request.Token), request.Token);
            request.Token.ThrowIfCancellationRequested();
            ShowGroups(groups);
            _hasSearchResults = true;
            OnPropertyChanged(nameof(IsEmpty));
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
        }
        finally
        {
            if (ReferenceEquals(_searchRun, request))
                _searchRun = null;
        }
    }

    private void ShowSearchChips()
    {
        var categories = _snapshot?.Categories ?? [];
        var selected = _selection.Category;
        if (selected is not null && !categories.Any(category => category.CategoryId == selected.CategoryId))
            categories = [.. categories, selected];

        var tagLabel = "Tag";
        if (_selection.Tag is { } tag)
            tagLabel += selected is null ? $" · {TagLabel(tag)}" : $" · {tag.Name}";

        Chips =
        [
            new ExpenseFilterChip(null, "Tutte", "", selected is null),
            new ExpenseFilterChip(null, tagLabel, "", _selection.Tag is not null, ExpenseChipKind.Tag),
            new ExpenseFilterChip(null, _selection.Period is { } period ? ItalianFormat.PeriodTitle(period) : "Periodo",
                "", _selection.Period is not null, ExpenseChipKind.Period),
            .. categories.Select(category => new ExpenseFilterChip(category.CategoryId, category.Name, category.ColorKey,
                category.CategoryId == selected?.CategoryId))
        ];
    }

    private async Task Show(Period? period, Guid? categoryId)
    {
        if (period is null)
            return;

        ErrorMessage = "";
        var filter = categoryId.HasValue ? ExpenseFilter.ForCategory(categoryId.Value) : ExpenseFilter.All;
        Result<ExpenseHistory> result;
        using (var scope = scopeFactory.CreateScope())
            result = await scope.ServiceProvider.GetRequiredService<ExpenseHistoryService>().Get(period, filter);

        if (result.IsFailure)
        {
            ErrorMessage = result.Error.Message;
            return;
        }

        _period = period;
        _categoryId = categoryId;
        var history = result.Value;
        ShowGroups(history.Groups);

        Chips =
        [
            new ExpenseFilterChip(null, "Tutte", "", !categoryId.HasValue),
            .. history.CategoryChips.Select(chip => new ExpenseFilterChip(chip.CategoryId, chip.Name, chip.ColorKey, chip.IsSelected))
        ];
        History = history;
    }

    private void ShowGroups(IReadOnlyList<HistoryGroup> groups)
    {
        if (!ExpenseGroup.Same(Groups, groups))
            Groups = groups.Select(group => new ExpenseGroup(group)).ToList();
    }

    private sealed record SearchSelection(string Text = "", ExpenseSearchCategory? Category = null,
        ExpenseSearchTag? Tag = null, Period? Period = null);
}
