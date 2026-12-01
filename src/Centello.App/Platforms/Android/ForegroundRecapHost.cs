using Centello.App.Pages;
using Centello.Application;
using Google.Android.Material.BottomSheet;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Centello.App;

internal sealed class ForegroundRecapHost : IDisposable
{
    private readonly MainActivity _activity;
    private readonly AppEntryRouter _router;
    private readonly IServiceScopeFactory _scopes;
    private readonly IFontManager _fonts;
    private readonly TimeProvider _clock;
    private readonly IRecapNoticeBoard _notices;
    private readonly INotificationPermission _permission;
    private readonly RecapNotificationPreference _preference;
    private readonly ISnackbar _snackbar;
    private readonly ILogger<ForegroundRecapHost> _logger;

    private readonly ForegroundRecapOpening _opening = new();
    private CancellationTokenSource? _pending;
    private BottomSheetDialog? _dialog;

    public ForegroundRecapHost(MainActivity activity, AppEntryRouter router, IServiceScopeFactory scopes, IFontManager fonts,
        TimeProvider clock, IRecapNoticeBoard notices, INotificationPermission permission,
        RecapNotificationPreference preference, ISnackbar snackbar, ILogger<ForegroundRecapHost> logger)
    {
        _activity = activity;
        _router = router;
        _scopes = scopes;
        _fonts = fonts;
        _clock = clock;
        _notices = notices;
        _permission = permission;
        _preference = preference;
        _snackbar = snackbar;
        _logger = logger;
        if (router.HasWaiting)
            _opening.ReceiveExternalEntry();

        _router.EntryReceived += OnEntryReceived;
    }

    public void Resume()
    {
        _opening.Resume(_router.HasWaiting);
        TryPresent();
    }

    public void Pause()
    {
        _opening.Pause();
        Dismiss();
    }

    public void Stop() => _opening.Stop();

    public void Dispose()
    {
        _router.EntryReceived -= OnEntryReceived;
        Pause();
    }

    private void OnEntryReceived(object? sender, EventArgs e)
    {
        _opening.ReceiveExternalEntry();
        Dismiss();
    }

    public void TryPresent()
    {
        if (!_activity.HasWindowFocus || Shell.Current is not AppShell { CurrentPage: { IsLoaded: true } page } shell
            || !_opening.TryTake())
            return;

        if (page is TodayPage or InsightsPage or CategoriesPage or SettingsPage && IsTarget(shell, page))
            _ = SelectAndPresent(shell, page);
    }

    private DateOnly LocalToday => DateOnly.FromDateTime(_clock.GetLocalNow().DateTime);

    private bool IsTarget(AppShell shell, Page page) => _opening.IsResumed && !_activity.IsFinishing && !_activity.IsDestroyed
        && !_router.HasWaiting && ReferenceEquals(Shell.Current, shell) && ReferenceEquals(shell.CurrentPage, page)
        && shell.Navigation.ModalStack.Count == 0 && page is not TodayPage { HasCaptureOverlay: true };

    private async Task SelectAndPresent(AppShell shell, Page page)
    {
        using var pending = new CancellationTokenSource();
        _pending = pending;
        shell.Navigating += OnNavigating;
        try
        {
            var today = LocalToday;
            var notificationsGranted = _notices.CanPost
                || (OperatingSystem.IsAndroidVersionAtLeast(33) && await _permission.IsGranted());
            using var scope = _scopes.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<ForegroundRecapService>();
            var result = await service.Select(today, notificationsGranted, pending.Token);
            if (result.IsFailure || result.Value is not { } choice)
                return;

            if (_activity.HasWindowFocus && CanPresent())
                await Present(shell, choice, OnFirstDraw);

            bool CanPresent() => !pending.IsCancellationRequested && today == LocalToday
                && IsTarget(shell, page) && service.CanPresent(choice);

            bool OnFirstDraw()
            {
                if (!CanPresent())
                    return false;

                service.Presented(choice);
                return true;
            }
        }
        catch (OperationCanceledException) when (pending.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Could not present the foreground recap sheet.");
        }
        finally
        {
            shell.Navigating -= OnNavigating;
            if (ReferenceEquals(_pending, pending))
                _pending = null;
        }

        void OnNavigating(object? sender, ShellNavigatingEventArgs e) => pending.Cancel();
    }

    private async Task Present(AppShell shell, ForegroundRecapSheet choice, Func<bool> onFirstDraw)
    {
        var isDark = Microsoft.Maui.Controls.Application.Current?.RequestedTheme == AppTheme.Dark;
        var presenter = new ForegroundRecapDialog(_activity, _fonts, isDark);
        var (dialog, content) = presenter.Create(choice, (current, primary) =>
        {
            if (ReferenceEquals(_dialog, current))
                _ = Answer(shell, choice, primary);
        });
        _dialog = dialog;

        var firstDraw = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        dialog.DismissEvent += (_, _) =>
        {
            if (ReferenceEquals(_dialog, dialog))
                _dialog = null;

            firstDraw.TrySetResult();
        };
        content.ViewTreeObserver!.PreDraw += OnPreDraw;
        try
        {
            dialog.Show();
            SystemBars.Apply(dialog.Window, isDark);
            await firstDraw.Task;
        }
        catch
        {
            if (ReferenceEquals(_dialog, dialog))
                Dismiss();

            throw;
        }
        finally
        {
            if (content.ViewTreeObserver is { IsAlive: true } observer)
                observer.PreDraw -= OnPreDraw;
        }

        void OnPreDraw(object? sender, EventArgs e)
        {
            if (!dialog.IsShowing || !content.IsShown || firstDraw.Task.IsCompleted)
                return;

            try
            {
                if (ReferenceEquals(_dialog, dialog) && !onFirstDraw())
                    Dismiss();

                firstDraw.TrySetResult();
            }
            catch (Exception exception)
            {
                firstDraw.TrySetException(exception);
            }
        }
    }

    private void Dismiss()
    {
        _pending?.Cancel();
        var dialog = _dialog;
        _dialog = null;
        dialog?.Dismiss();
    }

    private async Task OpenRecap(AppShell shell, Period period)
    {
        using var pending = new CancellationTokenSource();
        _pending = pending;
        try
        {
            await _router.OpenRecap(shell, period, pending.Token);
        }
        finally
        {
            if (ReferenceEquals(_pending, pending))
                _pending = null;
        }
    }

    private async Task Answer(AppShell shell, ForegroundRecapSheet choice, bool primary)
    {
        Dismiss();
        if (!_opening.IsResumed || _router.HasWaiting)
            return;

        try
        {
            switch (choice)
            {
                case ForegroundRecapSheet.MonthlyRecap recap when primary:
                    await OpenRecap(shell, recap.Period);
                    break;
                case ForegroundRecapSheet.NotificationOffer:
                    _opening.IsRequestingNotifications = primary;
                    if (primary)
                        await _preference.SetEnabled(true);

                    if (_opening.IsResumed)
                        _snackbar.Show(primary && _notices.CanPost
                            ? "Notifiche per il riepilogo attivate."
                            : "Puoi attivare le notifiche in Impostazioni.");
                    break;
            }
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Could not handle the foreground recap sheet action.");
        }
        finally
        {
            _opening.IsRequestingNotifications = false;
        }
    }
}
