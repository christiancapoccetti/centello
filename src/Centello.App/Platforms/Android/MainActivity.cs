using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Content.Res;
using Android.OS;
using Android.Views;
using Centello.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Centello.App;

// Android launchers and scheduled intents keep the Java component names from the published manifest.
[Activity(Name = "crc64d73031b65ce57f40.MainActivity", Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public partial class MainActivity : MauiAppCompatActivity
{
    private ForegroundRecapHost? _foregroundRecap;

    private static Microsoft.Maui.Controls.Application? App => Microsoft.Maui.Controls.Application.Current;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        if (IPlatformApplication.Current is { } platform)
            _foregroundRecap = ActivatorUtilities.CreateInstance<ForegroundRecapHost>(platform.Services, this);

        if (savedInstanceState is null)
            Receive(Intent);

        ApplySystemBars();
        if (App is not { } app)
            return;

        app.RequestedThemeChanged += OnRequestedThemeChanged;
        app.ModalPushed += OnModalPushed;
    }

    public override void OnConfigurationChanged(Configuration newConfig)
    {
        base.OnConfigurationChanged(newConfig);
        ApplySystemBars();
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        Receive(intent);
    }

    protected override void OnPostResume()
    {
        base.OnPostResume();
        _foregroundRecap?.Resume();
    }

    protected override void OnPause()
    {
        _foregroundRecap?.Pause();
        base.OnPause();
    }

    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus)
            _foregroundRecap?.TryPresent();
    }

    internal void OnShellReady() => _foregroundRecap?.TryPresent();

    protected override void OnDestroy()
    {
        _foregroundRecap?.Dispose();
        _saveLocation?.TrySetResult(null);
        if (App is { } app)
        {
            app.RequestedThemeChanged -= OnRequestedThemeChanged;
            app.ModalPushed -= OnModalPushed;
        }

        base.OnDestroy();
    }

    // A launch from Recents carries the first intent again: its entry was handled then.
    private static void Receive(Intent? intent)
    {
        if (intent is null || intent.Flags.HasFlag(ActivityFlags.LaunchedFromHistory))
            return;

        if (AppEntry.Parse(intent.DataString) is not AppEntry.Screen entry || IPlatformApplication.Current is not { } application)
            return;

        application.Services.GetRequiredService<AppEntryRouter>().Receive(entry);
    }

    private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e) => ApplySystemBars();

    // A modal page opens in a window of its own, which starts with the light icons of the Android theme.
    private void OnModalPushed(object? sender, ModalPushedEventArgs e) => ApplySystemBars();

    private void ApplySystemBars() => SystemBars.Apply(this, App?.RequestedTheme == AppTheme.Dark);

    // The story pauses the moment a finger lands, before any view decides what the touch is.
    public override bool DispatchTouchEvent(MotionEvent? e)
    {
        switch (e?.ActionMasked)
        {
            case MotionEventActions.Down:
                Touches?.Press();
                break;
            case MotionEventActions.Up or MotionEventActions.Cancel:
                Touches?.Release();
                break;
        }

        return base.DispatchTouchEvent(e);
    }

    private static StoryTouches? Touches => IPlatformApplication.Current?.Services.GetService<StoryTouches>();

    protected override void OnStop()
    {
        _foregroundRecap?.Stop();
        CancelRecording();
        base.OnStop();
    }

    private void CancelRecording() => _ = CancelRecordingSafely();

    private static async Task CancelRecordingSafely()
    {
        try
        {
            var platformApplication = IPlatformApplication.Current;
            if (platformApplication is null)
                return;

            var recorder = platformApplication.Services.GetRequiredService<ISpeechRecorder>();
            await recorder.Cancel();
        }
        catch (Exception)
        {
        }
    }
}
