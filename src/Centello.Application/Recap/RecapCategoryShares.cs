using Centello.Domain;

namespace Centello.Application;

internal static class RecapCategoryShares
{
    public static IReadOnlyList<RecapShare> For(RecapSpan span, IEnumerable<Expense> expenses, RecapCatalog catalog, long total)
    {
        var spending = expenses
            .GroupBy(expense => expense.CategoryId)
            .Select(group => (Category: catalog.Category(group.Key), Cents: group.Sum(expense => expense.Amount.Cents)))
            .OrderByDescending(spend => spend.Cents)
            .ThenBy(spend => spend.Category.Name, StringComparer.Ordinal)
            .ToList();

        var folded = spending.Count > RecapRules.MaxNamedCategories + 1;
        var shares = spending
            .Take(folded ? RecapRules.MaxNamedCategories : spending.Count)
            .Select(spend => Share(span, spend.Category, spend.Cents, total))
            .ToList();
        if (folded)
        {
            var rest = spending.Skip(RecapRules.MaxNamedCategories).ToList();
            var others = new RecapCategory(Guid.Empty, $"Altre {rest.Count} categorie", CategoryIcons.Fallback.Key,
                CategoryPalette.Fallback.Key);
            shares.Add(Share(span, others, rest.Sum(spend => spend.Cents), total));
        }

        return shares;
    }

    private static RecapShare Share(RecapSpan span, RecapCategory category, long cents, long total)
    {
        var fraction = (double)cents / total;
        return new RecapShare(category, fraction, RecapTexts.TotalMoney(span, cents),
            ItalianFormat.Percent((int)Math.Round(fraction * 100, MidpointRounding.AwayFromZero)));
    }
}
