using Centello.Domain;

namespace Centello.Application;

public sealed class ExpenseSearchService(ICategoryRepository categories, ITagRepository tags,
    IExpenseRepository expenses, Func<DateOnly>? today = null)
{
    private readonly Func<DateOnly> _today = today ?? (() => DateOnly.FromDateTime(DateTime.Today));

    public async Task<Result<ExpenseSearchSnapshot>> Load(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var categoryResult = await categories.GetAll(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (categoryResult.IsFailure)
            return Result<ExpenseSearchSnapshot>.Failure(categoryResult.Error);

        var tagResult = await tags.GetAll(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (tagResult.IsFailure)
            return Result<ExpenseSearchSnapshot>.Failure(tagResult.Error);

        var expenseResult = await expenses.GetBetween(DateOnly.MinValue, DateOnly.MaxValue, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (expenseResult.IsFailure)
            return Result<ExpenseSearchSnapshot>.Failure(expenseResult.Error);

        var snapshot = new ExpenseSearchSnapshot(expenseResult.Value, categoryResult.Value, tagResult.Value,
            _today(), cancellationToken);
        return Result<ExpenseSearchSnapshot>.Success(snapshot);
    }
}
