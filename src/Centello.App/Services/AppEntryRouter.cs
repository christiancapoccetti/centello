using System.Diagnostics;
using Centello.App.Pages;
using Centello.App.ViewModels;
using Centello.Application;

namespace Centello.App;

/// <summary>Opens what a tap from outside the app asked for, once the Shell can navigate. MainActivity hands it the
/// entry of each intent and the window's activation opens it, so a cold and a warm start take the same path. One slot:
/// a newer entry replaces one still waiting. It rebuilds the Oggi tab with one route, so an editor never lands on top
/// of another, and it asks first when a page of that tab holds unsaved input.</summary>
public sealed class AppEntryRouter(IConfirmation confirmation, InsightsViewModel insights)
{
    private readonly AppEntryInbox _inbox = new();

    public bool HasWaiting => _inbox.HasWaiting;

    public event EventHandler? EntryReceived;

    public void Receive(AppEntry.Screen entry)
    {
        _inbox.Receive(entry);
        EntryReceived?.Invoke(this, EventArgs.Empty);
    }

    public void Receive(ExpenseDraft draft)
    {
        _inbox.Receive(draft);
        EntryReceived?.Invoke(this, EventArgs.Empty);
    }

    public async Task OpenWaiting()
    {
        if (Shell.Current is not { } shell || _inbox.Take() is not { } waiting)
            return;

        if (waiting.Entry is AppEntry.Screen.Recap recap)
        {
            await OpenRecap(shell, recap.Period);
            return;
        }

        var (route, rebuildsToday) = RouteOf(waiting.Entry);
        if (rebuildsToday && StackOf<TodayPage>(shell).OfType<IHoldsUnsavedInput>().Any(page => page.HasUnsavedInput)
            && !await confirmation.AskToDiscard())
            return;

        // The same absolute route as the one on screen is no navigation at all: leave the editor first so the new one
        // is built and takes its query.
        if (rebuildsToday && StackOf<TodayPage>(shell).Any(page => page is not null))
            await shell.GoToAsync($"//{nameof(TodayPage)}");

        if (waiting.Draft is { } draft)
            await ExpenseEditorPage.OpenDraft(draft, fromOutside: true);
        else
            await shell.GoToAsync(route);
    }

    public async Task OpenRecap(Shell shell, Period period, CancellationToken cancellationToken = default)
    {
        // Reopening the same route would keep its old story. Start at its tab root so Back lands on the chosen period.
        if (StackOf<InsightsPage>(shell).OfType<RecapPage>().Any())
            await shell.GoToAsync($"//{nameof(InsightsPage)}");

        if (cancellationToken.IsCancellationRequested)
            return;

        await insights.Show(period);
        if (!cancellationToken.IsCancellationRequested)
            await shell.GoToAsync($"//{nameof(InsightsPage)}/{RecapPage.Route(period)}");
    }

    private static IReadOnlyList<Page?> StackOf<TRoot>(Shell shell) =>
        shell.Items
            .SelectMany(item => item.Items)
            .Where(section => section.Items.Any(content => content.Route.EndsWith(typeof(TRoot).Name)))
            .SelectMany(section => section.Navigation.NavigationStack)
            .ToList();

    private static (string Route, bool RebuildsToday) RouteOf(AppEntry.Screen entry) => entry switch
    {
        AppEntry.Screen.Today => ($"//{nameof(TodayPage)}", true),
        AppEntry.Screen.NewExpense expense =>
            ($"//{nameof(TodayPage)}/{ExpenseEditorPage.Route(categoryId: expense.CategoryId, fromOutside: true)}", true),
        AppEntry.Screen.Draft => ($"//{nameof(TodayPage)}/{ExpenseEditorPage.Route(fromOutside: true)}", true),
        AppEntry.Screen.Settings => ($"//{nameof(SettingsPage)}", false),
        AppEntry.Screen.AiInvite => (AiInvitePage.Route, false),
        _ => throw new UnreachableException()
    };
}
