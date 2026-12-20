using Centello.Domain;

namespace Centello.Application.Tests;

public sealed class ExpenseSearchService_should_expected_behavior
{
    private static readonly DateOnly Today = new(2026, 11, 19);
    private static readonly DateOnly OlderDay = new(2025, 11, 19);
    private readonly FakeCategoryRepository _categories = new();
    private readonly FakeTagRepository _tags = new();
    private readonly FakeExpenseRepository _expenses = new();

    [Theory]
    [InlineData("  cAFFÈ (1)  ")]
    [InlineData("ristOrÀnti")]
    [InlineData("prima COLAZIONE")]
    public async Task Should_match_a_literal_substring_in_note_category_or_tag(string text)
    {
        var food = Category("Ristorànti");
        var other = Category("Casa");
        var breakfast = Tag(food, "Prima colazione");
        var match = Spend(food, OlderDay, "Un Caffè (1)", breakfast, automatic: true);
        Spend(other, Today, "Un Caffe 1");

        var snapshot = await Load();
        var group = Assert.Single(snapshot.Find(new ExpenseSearchQuery(text)));

        Assert.Equal("mer 19 nov 2025", group.Label);
        var row = Assert.Single(group.Rows);
        Assert.Equal(new HistoryRow(match.ExpenseId, "Ristorànti", "Un Caffè (1) · Prima colazione · automatica",
            "1,00 €", "food", "mint"), row);
    }

    [Theory]
    [InlineData("Cinema")]
    [InlineData("CINEMA")]
    public async Task Should_show_an_identical_note_and_tag_once(string tagName)
    {
        var leisure = Category("Svago");
        var tag = Tag(leisure, tagName);
        var expense = Spend(leisure, Today, "Cinema", tag, automatic: true);
        var snapshot = await Load();

        var group = Assert.Single(snapshot.Find(new ExpenseSearchQuery("cinema", TagId: tag.TagId)));

        Assert.Equal(expense.ExpenseId, Assert.Single(group.Rows).ExpenseId);
        Assert.Equal("Cinema · automatica", group.Rows[0].Detail);
    }

    [Theory]
    [InlineData("caffe")]
    [InlineData("caffè .")]
    public async Task Should_not_fold_accents_or_interpret_punctuation(string text)
    {
        Spend(Category("Ristoranti"), Today, "Un Caffè (1)");

        var snapshot = await Load();

        Assert.Empty(snapshot.Find(new ExpenseSearchQuery(text)));
    }

    [Fact]
    public async Task Should_offer_used_archived_choices_and_identify_same_named_tags_by_owner()
    {
        var food = Category("Ristoranti");
        var home = Category("Casa");
        var firstTag = Tag(food, "Extra");
        var secondTag = Tag(home, "Extra");
        home.Archive();
        secondTag.Archive();
        Category("Inutilizzata");
        Tag(home, "Inutilizzato");
        Spend(home, OlderDay, tag: secondTag);
        Spend(food, Today, tag: firstTag);
        Spend(food, Today, tag: firstTag);

        var snapshot = await Load();

        Assert.Equal([new ExpenseSearchCategory(home.CategoryId, "Casa", "mint"),
            new ExpenseSearchCategory(food.CategoryId, "Ristoranti", "mint")], snapshot.Categories);
        Assert.Equal([new ExpenseSearchTag(secondTag.TagId, home.CategoryId, "Extra"),
            new ExpenseSearchTag(firstTag.TagId, food.CategoryId, "Extra")], snapshot.Tags);
        Assert.Equal([Period.Month(2026, 11), Period.Year(2026), Period.Month(2025, 11), Period.Year(2025)], snapshot.Periods);
        var archivedRow = Assert.Single(Assert.Single(snapshot.Find(new ExpenseSearchQuery("casa"))).Rows);
        Assert.Equal(("Casa", "Extra"), (archivedRow.Title, archivedRow.Detail));
    }

    [Fact]
    public async Task Should_filter_without_text_and_combine_ids_text_and_inclusive_dates()
    {
        var food = Category("Ristoranti");
        var home = Category("Casa");
        var firstTag = Tag(food, "Extra");
        var secondTag = Tag(home, "Extra");
        var from = new DateOnly(2026, 11, 1);
        var first = Spend(food, from, "Cena", firstTag);
        var second = Spend(food, Today, "Cena", firstTag);
        var older = Spend(food, OlderDay, "Cena", firstTag);
        Spend(home, Today, "Cena", secondTag);
        Spend(food, Today, "Pranzo", firstTag);
        Spend(food, Today, "Cena");
        var snapshot = await Load();

        Assert.Equal(4, Rows(snapshot.Find(new ExpenseSearchQuery("  ", TagId: firstTag.TagId))).Count());
        Assert.Equal(5, Rows(snapshot.Find(new ExpenseSearchQuery(CategoryId: food.CategoryId))).Count());
        Assert.Equal(5, Rows(snapshot.Find(new ExpenseSearchQuery(From: from, To: Today))).Count());
        Assert.Equal([older.ExpenseId], Rows(snapshot.Find(new ExpenseSearchQuery(To: OlderDay))));
        Assert.Equal([second.ExpenseId, first.ExpenseId], Rows(snapshot.Find(
            new ExpenseSearchQuery("CENA", food.CategoryId, firstTag.TagId, from, Today))));
        Assert.Empty(snapshot.Find(new ExpenseSearchQuery(CategoryId: food.CategoryId, TagId: secondTag.TagId)));
    }

    [Fact]
    public async Task Should_group_matches_by_day_and_keep_id_order_and_filtered_totals()
    {
        var food = Category("Ristoranti");
        var first = new Guid("00000000-0000-7000-8000-000000000001");
        var second = new Guid("00000000-0000-7000-8000-000000000002");
        Spend(food, Today, "Cena", cents: 100, id: first);
        var older = Spend(food, OlderDay, "Cena", cents: 500);
        Spend(food, Today, "Cena", cents: 200, id: second);
        Spend(food, Today, "Pranzo", cents: 1000);

        var snapshot = await Load();
        var groups = snapshot.Find(new ExpenseSearchQuery("Cena"));

        Assert.Equal(["Oggi", "mer 19 nov 2025"], groups.Select(group => group.Label));
        Assert.Equal(["3,00 €", "5,00 €"], groups.Select(group => group.Total));
        Assert.Equal([second, first, older.ExpenseId], Rows(groups));
    }

    [Fact]
    public async Task Should_find_the_first_and_last_representable_dates()
    {
        var food = Category("Ristoranti");
        var first = Spend(food, DateOnly.MinValue);
        var last = Spend(food, DateOnly.MaxValue);
        var snapshot = await Load();
        var lastMonth = Assert.Single(snapshot.Periods, period => period == Period.Month(9999, 12));

        Assert.Equal([last.ExpenseId, first.ExpenseId], Rows(snapshot.Find(new ExpenseSearchQuery())));
        Assert.Equal([last.ExpenseId], Rows(snapshot.Find(new ExpenseSearchQuery(From: lastMonth.Start, To: lastMonth.End))));
    }

    [Fact]
    public async Task Should_keep_a_detached_snapshot_of_labels_and_expenses()
    {
        var food = Category("Ristoranti");
        var tag = Tag(food, "Extra");
        var expense = Spend(food, Today, tag: tag);
        var snapshot = await Load();
        _expenses.Items.Clear();
        _categories.Items.Clear();
        _tags.Items.Clear();

        Assert.Equal([expense.ExpenseId], Rows(snapshot.Find(new ExpenseSearchQuery("Extra"))));
        Assert.Single(snapshot.Categories);
        Assert.Single(snapshot.Tags);
    }

    [Fact]
    public async Task Should_return_empty_results_and_choices_when_the_archive_is_empty()
    {
        Category("Inutilizzata");
        var snapshot = await Load();

        Assert.Empty(snapshot.Find(new ExpenseSearchQuery()));
        Assert.Empty(snapshot.Categories);
        Assert.Empty(snapshot.Tags);
        Assert.Empty(snapshot.Periods);
    }

    [Fact]
    public async Task Should_cancel_loading_and_searching()
    {
        using var cancellation = new CancellationTokenSource();
        var snapshot = await Load();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Service().Load(cancellation.Token));
        Assert.ThrowsAny<OperationCanceledException>(() => snapshot.Find(new ExpenseSearchQuery(), cancellation.Token));
    }

    [Theory]
    [InlineData("category")]
    [InlineData("tag")]
    [InlineData("expense")]
    public async Task Should_return_the_repository_failure(string repository)
    {
        var failed = new Error("Test.Failed", "Operazione non riuscita.");
        _categories.Failure = repository == "category" ? failed : null;
        _tags.Failure = repository == "tag" ? failed : null;
        _expenses.Failure = repository == "expense" ? failed : null;

        var result = await Service().Load();

        Assert.Equal(failed, result.Error);
    }

    private static IEnumerable<Guid> Rows(IReadOnlyList<HistoryGroup> groups) =>
        groups.SelectMany(group => group.Rows).Select(row => row.ExpenseId);

    private ExpenseSearchService Service() => new(_categories, _tags, _expenses, () => Today);

    private async Task<ExpenseSearchSnapshot> Load()
    {
        var result = await Service().Load();
        Assert.True(result.IsSuccess);
        return result.Value;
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

    private Expense Spend(Category category, DateOnly date, string note = "", Tag? tag = null,
        bool automatic = false, long cents = 100, Guid? id = null)
    {
        var expense = new Expense(id ?? Guid.NewGuid(), category.CategoryId, new Money(cents), date, tag?.TagId, note,
            recurringPaymentId: automatic ? Guid.NewGuid() : null);
        _expenses.Items.Add(expense);
        return expense;
    }
}
