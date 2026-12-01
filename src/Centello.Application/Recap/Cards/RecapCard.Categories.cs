namespace Centello.Application;

public abstract partial record RecapCard
{
    /// <summary>Where the money went: a block per category, as tall as its share. Past six named categories the rest
    /// fold into one "Altre N categorie" block, unless that would hide a single category.</summary>
    public sealed record Categories(RecapPhrase Lead, IReadOnlyList<RecapShare> Shares) : RecapCard
    {
        public override RecapSurface Bottom => RecapSurface.Block(Shares[^1].Category.ColorKey);

        public override T Accept<T>(IRecapCardVisitor<T> visitor) => visitor.Categories(this);

        internal static RecapCard? Of(RecapScope scope)
        {
            var span = scope.Span;
            var spent = scope.Spending.Spent;
            var shares = RecapCategoryShares.For(span, scope.Spending.Current, scope.Catalog, spent);
            if (shares.Count < RecapRules.MinCategories)
                return null;

            var first = shares[0];
            return new Categories(new RecapPhrase("Dove sono andati i ", RecapTexts.TotalMoney(span, spent)), shares)
            {
                Row = new RecapSummaryRow(MaterialSymbols.DonutSmall, "Prima categoria", $"{first.Category.Name} · {first.Share}")
            };
        }
    }
}
