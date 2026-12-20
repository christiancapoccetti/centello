using Centello.App.Controls;
using Centello.App.ViewModels;
using Centello.Application;

namespace Centello.App.Pages;

public partial class ExpensesPage : ContentPage, IQueryAttributable
{
    private readonly ExpensesViewModel _viewModel;
    private bool _isInitialized;
    private bool _isOnScreen;
    private bool _didFocusSearch;

    public ExpensesPage(ExpensesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        BrowseLayout.FindTrigger(PageLayout).IsActiveChanged += (_, _) => ShowSelectedChip();
    }

    public static string Route(Period month, Guid? categoryId = null, bool search = false) =>
        $"{nameof(ExpensesPage)}?year={month.Start.Year}&month={month.Start.Month}"
        + (categoryId.HasValue ? $"&categoryId={categoryId}" : "")
        + (search ? "&search=true" : "");

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (_isInitialized)
            return;

        _isInitialized = true;
        var month = query.TryGetValue("year", out var yearValue) && int.TryParse(yearValue?.ToString(), out var year)
            && query.TryGetValue("month", out var monthValue) && int.TryParse(monthValue?.ToString(), out var number)
                ? Period.Month(year, number)
                : Period.MonthOf(DateOnly.FromDateTime(DateTime.Today));
        Guid? categoryId = query.TryGetValue("categoryId", out var categoryValue)
            && Guid.TryParse(categoryValue?.ToString(), out var id)
                ? id
                : null;
        var search = query.TryGetValue("search", out var searchValue) && bool.TryParse(searchValue?.ToString(), out var enabled) && enabled;
        _viewModel.Initialize(month, categoryId, search);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _isOnScreen = true;
        FocusSearchOnce();
        await _viewModel.Load();
        if (_isOnScreen && _viewModel.IsMonthly)
            ShowSelectedChip();
    }

    protected override void OnDisappearing()
    {
        _isOnScreen = false;
        _viewModel.CancelSearch();
        base.OnDisappearing();
    }

    private void OnSearchLoaded(object? sender, EventArgs e) => FocusSearchOnce();

    private void FocusSearchOnce()
    {
        if (!_viewModel.IsSearch || !_isOnScreen || _didFocusSearch || !SearchEntry.IsLoaded)
            return;

        Dispatcher.Dispatch(async () =>
        {
            if (!_isOnScreen || _didFocusSearch)
                return;

            _didFocusSearch = SearchEntry.Focus();
            if (_didFocusSearch)
                await SearchEntry.ShowSoftInputAsync(CancellationToken.None);
        });
    }

    private async void OnSearchChanged(object? sender, TextChangedEventArgs e)
    {
        if (!_viewModel.IsSearch)
            return;

        var text = e.NewTextValue ?? "";
        ClearSearchButton.IsVisible = text.Length > 0;
        await _viewModel.Search(text);
    }

    private void OnClearSearchClicked(object? sender, EventArgs e) => SearchEntry.Text = "";

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await HideSearchKeyboard();
        await Shell.Current.GoToAsync("..");
    }

    private async void OnPreviousTapped(object? sender, EventArgs e) => await _viewModel.ShowPrevious();

    private async void OnNextTapped(object? sender, EventArgs e) => await _viewModel.ShowNext();

    private async void OnChipTapped(object? sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: ExpenseFilterChip chip })
            return;

        switch (chip.Kind)
        {
            case ExpenseChipKind.Tag:
                await ChooseTag();
                break;
            case ExpenseChipKind.Period:
                await ChoosePeriod();
                break;
            case ExpenseChipKind.Category when !chip.IsSelected:
                await _viewModel.Filter(chip.CategoryId);
                ShowSelectedChip();
                break;
        }
    }

    private async Task ChooseTag()
    {
        const string cancel = "Annulla";
        await HideSearchKeyboard();
        var choices = new Dictionary<string, Guid?> { ["Tutti i tag"] = null };
        foreach (var tag in _viewModel.SearchTags)
        {
            var name = _viewModel.TagLabel(tag);
            var label = name;
            for (var index = 2; label == cancel || choices.ContainsKey(label); index++)
                label = $"{name} ({index})";
            choices.Add(label, tag.TagId);
        }

        var chosen = await DisplayActionSheetAsync("Tag", cancel, null, choices.Keys.ToArray());
        if (chosen is not null && choices.TryGetValue(chosen, out var tagId))
            await _viewModel.FilterTag(tagId);
    }

    private async Task ChoosePeriod()
    {
        const string cancel = "Annulla";
        const string all = "Tutti i periodi";
        await HideSearchKeyboard();
        var periods = _viewModel.SearchPeriods;
        var years = periods.Where(period => period.Kind == PeriodKind.Year)
            .ToDictionary(period => period.Start.Year.ToString());
        var chosenYear = await DisplayActionSheetAsync("Periodo", cancel, null, [all, .. years.Keys]);
        if (chosenYear == all)
        {
            await _viewModel.FilterPeriod(null);
            return;
        }

        if (chosenYear is null || !years.TryGetValue(chosenYear, out var year))
            return;

        var choices = new Dictionary<string, Period> { [$"Tutto il {chosenYear}"] = year };
        foreach (var month in periods.Where(period => period.Start.Year == year.Start.Year && period.Kind == PeriodKind.Month))
            choices.Add(ItalianFormat.MonthTitle(month.Start.Month), month);
        var chosen = await DisplayActionSheetAsync($"Periodo · {chosenYear}", cancel, null, choices.Keys.ToArray());
        if (chosen is not null && choices.TryGetValue(chosen, out var selected))
            await _viewModel.FilterPeriod(selected);
    }

    private async void OnShowAllClicked(object? sender, EventArgs e) => await _viewModel.Filter(null);

    private async void OnExpenseOpened(object? sender, Guid expenseId)
    {
        await HideSearchKeyboard();
        await Shell.Current.GoToAsync(ExpenseEditorPage.Route(expenseId));
    }

    private async Task HideSearchKeyboard()
    {
        if (!_viewModel.IsSearch || !SearchEntry.IsFocused)
            return;

        await SearchEntry.HideSoftInputAsync(CancellationToken.None);
        SearchEntry.Unfocus();
    }

    private void ShowSelectedChip() => Dispatcher.Dispatch(async () =>
    {
        var selected = ChipScroll.GetVisualTreeDescendants().OfType<Chip>()
            .FirstOrDefault(chip => chip.BindingContext is ExpenseFilterChip { IsSelected: true, Kind: ExpenseChipKind.Category });
        if (selected is not null)
            await ChipScroll.ScrollToAsync(selected, ScrollToPosition.Center, true);
    });
}
