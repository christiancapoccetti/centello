using Centello.App.ViewModels;
using Centello.Domain;

namespace Centello.Application.Tests;

public sealed class ExpensesViewModel_should_expected_behavior
{
    private static readonly DateOnly Today = new(2026, 12, 20);
    private static readonly Period Origin = Period.Month(2026, 12);
    private static readonly Period November = Period.Month(2025, 11);
    private readonly FakeCategoryRepository _categories = new();
    private readonly FakeTagRepository _tags = new();
    private readonly FakeExpenseRepository _expenses = new();

    [Fact]
    public async Task Should_keep_monthly_history_local_to_the_selected_month()
    {
        var food = Category("Alimentari");
        var recent = Spend(food, Today, "Cena");
        Spend(food, November.Start, "Cena");
        var previous = Spend(food, Origin.Previous().Start, "Pranzo");
        var viewModel = ViewModel(isSearch: false);

        await viewModel.Load();
        Assert.Equal(Origin, viewModel.History?.Period);
        Assert.Equal([recent.ExpenseId], Rows(viewModel));

        await viewModel.ShowPrevious();
        Assert.Equal(Origin.Previous(), viewModel.History?.Period);
        Assert.Equal([previous.ExpenseId], Rows(viewModel));
    }

    [Fact]
    public async Task Should_combine_filters_across_history_and_clear_only_the_text()
    {
        var food = Category("Alimentari");
        var home = Category("Casa");
        var foodTag = Tag(food, "Extra");
        var homeTag = Tag(home, "Extra");
        var recent = Spend(food, Today, "Cena", foodTag);
        var dinner = Spend(food, November.Start, "Cena", foodTag);
        var lunch = Spend(food, November.Start.AddDays(1), "Pranzo", foodTag);
        Spend(home, November.Start, "Cena", homeTag);
        var viewModel = ViewModel();
        await viewModel.Load();

        Assert.Equal(4, Rows(viewModel).Count());
        Assert.Contains(November, viewModel.SearchPeriods);
        Assert.Equal(2, viewModel.SearchTags.Count);
        await viewModel.FilterTag(foodTag.TagId);
        Assert.Equal([recent.ExpenseId, lunch.ExpenseId, dinner.ExpenseId], Rows(viewModel));
        Assert.Contains(viewModel.Chips, chip => chip.Kind == ExpenseChipKind.Tag && chip.IsSelected
            && chip.Name == "Tag · Extra · Alimentari");
        await viewModel.Filter(food.CategoryId);
        await viewModel.FilterPeriod(November);
        await viewModel.Search("cena");
        Assert.Equal([dinner.ExpenseId], Rows(viewModel));

        await viewModel.Search("");
        Assert.Equal([lunch.ExpenseId, dinner.ExpenseId], Rows(viewModel));
        Assert.Contains(viewModel.Chips, chip => chip.CategoryId == food.CategoryId && chip.IsSelected);
        Assert.Contains(viewModel.Chips, chip => chip.Kind == ExpenseChipKind.Tag && chip.IsSelected);
        Assert.Contains(viewModel.Chips, chip => chip.Kind == ExpenseChipKind.Period && chip.IsSelected);

        await viewModel.FilterPeriod(null);
        Assert.Equal([recent.ExpenseId, lunch.ExpenseId, dinner.ExpenseId], Rows(viewModel));
        await viewModel.FilterTag(null);
        Assert.Equal(3, Rows(viewModel).Count());
    }

    [Fact]
    public async Task Should_clear_the_tag_when_its_category_becomes_incompatible()
    {
        var food = Category("Alimentari");
        var home = Category("Casa");
        var foodTag = Tag(food, "Extra");
        var homeTag = Tag(home, "Extra");
        Spend(food, Today, "Cena", foodTag);
        var homeExpense = Spend(home, Today, "Cena", homeTag);
        var viewModel = ViewModel();
        await viewModel.Load();
        await viewModel.FilterTag(foodTag.TagId);

        await viewModel.Filter(home.CategoryId);

        Assert.Equal([homeExpense.ExpenseId], Rows(viewModel));
        Assert.Equal(homeTag.TagId, Assert.Single(viewModel.SearchTags).TagId);
        Assert.DoesNotContain(viewModel.Chips, chip => chip.Kind == ExpenseChipKind.Tag && chip.IsSelected);
    }

    [Fact]
    public async Task Should_keep_filters_and_refresh_expenses_after_the_editor_closes()
    {
        var food = Category("Alimentari");
        var tag = Tag(food, "Extra");
        var old = Spend(food, November.Start, "Cena", tag);
        Spend(food, Today, "Cena", tag);
        var viewModel = ViewModel();
        await viewModel.Load();
        await viewModel.Search("cena");
        await viewModel.Filter(food.CategoryId);
        await viewModel.FilterTag(tag.TagId);
        await viewModel.FilterPeriod(November);
        Assert.Equal([old.ExpenseId], Rows(viewModel));

        viewModel.CancelSearch();
        await _expenses.Delete(old.ExpenseId);
        await viewModel.Load();

        Assert.True(viewModel.IsEmpty);
        Assert.Contains(viewModel.Chips, chip => chip.CategoryId == food.CategoryId && chip.IsSelected);
        Assert.Contains(viewModel.Chips, chip => chip.Kind == ExpenseChipKind.Tag && chip.IsSelected);
        Assert.Contains(viewModel.Chips, chip => chip.Kind == ExpenseChipKind.Period && chip.IsSelected);

        var added = Spend(food, November.Start, "Cena nuova", tag);
        Spend(food, November.Start, "Pranzo", tag);
        await viewModel.Load();

        Assert.Equal([added.ExpenseId], Rows(viewModel));
    }

    [Fact]
    public async Task Should_clear_filters_individually_when_their_last_expense_is_deleted()
    {
        var food = Category("Alimentari");
        var home = Category("Casa");
        var tag = Tag(food, "Extra");
        var removed = Spend(food, November.Start, "Cena", tag);
        var dinner = Spend(food, Today, "Cena");
        Spend(food, Today, "Pranzo");
        Spend(home, Today, "Cena");
        var viewModel = ViewModel();
        await viewModel.Load();
        await viewModel.Search("cena");
        await viewModel.Filter(food.CategoryId);
        await viewModel.FilterTag(tag.TagId);
        await viewModel.FilterPeriod(November);

        await _expenses.Delete(removed.ExpenseId);
        await viewModel.Load();
        Assert.True(viewModel.IsEmpty);
        Assert.Empty(viewModel.SearchTags);
        Assert.DoesNotContain(November, viewModel.SearchPeriods);

        await viewModel.FilterTag(null);
        Assert.True(viewModel.IsEmpty);
        Assert.DoesNotContain(viewModel.Chips, chip => chip.Kind == ExpenseChipKind.Tag && chip.IsSelected);
        Assert.Contains(viewModel.Chips, chip => chip.Kind == ExpenseChipKind.Period && chip.IsSelected);

        await viewModel.FilterPeriod(null);
        Assert.Equal([dinner.ExpenseId], Rows(viewModel));
    }

    [Fact]
    public async Task Should_hide_failed_refresh_results_and_retry_with_the_latest_search_and_filters()
    {
        var food = Category("Alimentari");
        var home = Category("Casa");
        var tag = Tag(food, "Extra");
        Spend(food, November.Start, "Cena", tag);
        var removed = Spend(food, November.Start, "Pranzo", tag);
        Spend(food, November.Start, "Pranzo");
        Spend(food, Today, "Pranzo", tag);
        Spend(home, November.Start, "Pranzo", Tag(home, "Extra"));
        var viewModel = ViewModel();
        await viewModel.Load();
        await viewModel.Filter(food.CategoryId);
        await viewModel.FilterTag(tag.TagId);
        await viewModel.FilterPeriod(November);
        await viewModel.Search("cena");
        Assert.Single(Rows(viewModel));

        await _expenses.Delete(removed.ExpenseId);
        _expenses.Failure = new Error("Test.Read", "Errore");
        await viewModel.Load();
        await viewModel.Search("pranzo");

        Assert.Empty(Rows(viewModel));
        Assert.Empty(viewModel.Chips);
        Assert.False(viewModel.HasGroups);
        Assert.False(viewModel.IsEmpty);
        Assert.Equal("Errore", viewModel.ErrorMessage);

        _expenses.Failure = null;
        var added = Spend(food, November.Start, "Pranzo nuovo", tag);
        await viewModel.Load();

        Assert.Equal([added.ExpenseId], Rows(viewModel));
        Assert.Equal("", viewModel.ErrorMessage);
    }

    [Fact]
    public async Task Should_apply_the_latest_text_when_loading_finishes_and_ignore_an_older_error()
    {
        var food = Category("Alimentari");
        var dinner = Spend(food, Today, "Cena");
        Spend(food, Today, "Pranzo");
        var categories = new SlowFirstRead(_categories);
        var viewModel = ViewModel(categories: categories);

        var older = viewModel.Load();
        await categories.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await viewModel.Search("cena");
        await viewModel.Load();
        categories.FirstResult.SetResult(Result<IReadOnlyList<Category>>.Failure(new Error("Test.Read", "Errore")));
        await older;

        Assert.Equal([dinner.ExpenseId], Rows(viewModel));
        Assert.Equal("", viewModel.ErrorMessage);
    }

    private static IEnumerable<Guid> Rows(ExpensesViewModel viewModel) =>
        viewModel.Groups.SelectMany(group => group).Select(row => row.ExpenseId);

    private ExpensesViewModel ViewModel(bool isSearch = true, ICategoryRepository? categories = null)
    {
        var provider = new FakeServiceProvider(
            new ExpenseSearchService(categories ?? _categories, _tags, _expenses, () => Today),
            new ExpenseHistoryService(_categories, _tags, _expenses, () => Today));
        var viewModel = new ExpensesViewModel(new FakeScopeFactory(provider));
        viewModel.Initialize(Origin, null, isSearch);
        return viewModel;
    }

    private Category Category(string name)
    {
        var category = new Category(Guid.NewGuid(), name, "food", "mint");
        _categories.Items.Add(category);
        return category;
    }

    private Tag Tag(Category category, string name)
    {
        var tag = new Tag(Guid.NewGuid(), category.CategoryId, name);
        _tags.Items.Add(tag);
        return tag;
    }

    private Expense Spend(Category category, DateOnly date, string note, Tag? tag = null)
    {
        var expense = new Expense(Guid.NewGuid(), category.CategoryId, new Money(100), date, tag?.TagId, note);
        _expenses.Items.Add(expense);
        return expense;
    }

    private sealed class SlowFirstRead(FakeCategoryRepository categories) : ICategoryRepository
    {
        private int _reads;
        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource<Result<IReadOnlyList<Category>>> FirstResult { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<Result<IReadOnlyList<Category>>> GetAll(CancellationToken cancellationToken = default)
        {
            if (Interlocked.Increment(ref _reads) != 1)
                return categories.GetAll(cancellationToken);

            Started.SetResult();
            return FirstResult.Task;
        }

        public Task<Result<Category?>> Get(Guid categoryId, CancellationToken cancellationToken = default) =>
            categories.Get(categoryId, cancellationToken);

        public Task<Result> Add(Category category, IReadOnlyList<Tag> tags, CancellationToken cancellationToken = default) =>
            categories.Add(category, tags, cancellationToken);

        public Task<Result> Update(Category category, CancellationToken cancellationToken = default) =>
            categories.Update(category, cancellationToken);
    }
}
