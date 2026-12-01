using Android.App;
using Android.Content.Res;
using Android.Graphics.Drawables;
using Android.Text;
using Android.Text.Style;
using Android.Util;
using Android.Views;
using Android.Widget;
using AndroidX.Core.View;
using Centello.App.Theming;
using Centello.Application;
using Google.Android.Material.BottomSheet;
using Microsoft.Maui.Platform;
using NativeButton = Android.Widget.Button;
using NativeColor = Android.Graphics.Color;
using NativeOrientation = Android.Widget.Orientation;
using NativeScrollView = Android.Widget.ScrollView;
using NativeView = Android.Views.View;

namespace Centello.App;

internal sealed class ForegroundRecapDialog(Activity activity, IFontManager fonts, bool isDark)
{
    private const int Match = ViewGroup.LayoutParams.MatchParent;
    private const int Wrap = ViewGroup.LayoutParams.WrapContent;

    public (BottomSheetDialog Dialog, NativeView Content) Create(ForegroundRecapSheet choice, Action<BottomSheetDialog, bool> answer)
    {
        var dialog = new BottomSheetDialog(activity);
        var content = Column();
        content.SetPadding(Dp(24), Dp(12), Dp(24), Dp(14));
        var surface = Shape(ThemeColor.Ground, 0);
        var corner = Dp(28);
        surface.SetCornerRadii([corner, corner, corner, corner, 0, 0, 0, 0]);
        content.Background = surface;

        var grip = new NativeView(activity) { Background = Shape(ThemeColor.Outline, 2) };
        content.AddView(grip, new LinearLayout.LayoutParams(Dp(36), Dp(4))
        {
            Gravity = GravityFlags.CenterHorizontal,
            BottomMargin = Dp(24)
        });

        switch (choice)
        {
            case ForegroundRecapSheet.MonthlyRecap recap:
                MonthlyRecap(content, recap);
                Actions(content, "Apri il riepilogo", "Chiudi", primary => answer(dialog, primary));
                break;
            case ForegroundRecapSheet.NotificationOffer offer:
                NotificationOffer(content, offer);
                Actions(content, "Attiva notifiche", "Non ora", primary => answer(dialog, primary));
                var hint = Text("Puoi cambiare idea in Impostazioni.", 13, Fonts.Regular, ThemeColor.Mute);
                hint.Gravity = GravityFlags.Center;
                Add(content, hint, top: 10);
                break;
        }

        var viewport = new NativeScrollView(activity);
        viewport.AddView(content, new FrameLayout.LayoutParams(Match, Wrap));
        dialog.SetContentView(viewport);
        dialog.SetCanceledOnTouchOutside(true);
        var behavior = dialog.Behavior;
        behavior.MaxWidth = Dp(480);
        behavior.SkipCollapsed = true;
        behavior.State = BottomSheetBehavior.StateExpanded;
        dialog.FindViewById<FrameLayout>(Resource.Id.design_bottom_sheet)?.SetBackgroundColor(NativeColor.Transparent);
        dialog.Window?.SetDimAmount(0.5f);
        return (dialog, viewport);
    }

    private void MonthlyRecap(LinearLayout content, ForegroundRecapSheet.MonthlyRecap recap)
    {
        var period = recap.Period;
        var title = RecapSchedule.NoticeFor(period).Title;
        Heading(content, title, $"Scopri dove sono finiti i tuoi soldi dal 1° al {ItalianFormat.LongDate(period.End)}.");
        var preview = Preview(content);
        Add(preview, Text("Totale del mese", 14, Fonts.Regular, ThemeColor.Mute));

        var total = Text(ItalianFormat.Money(recap.TotalCents), 48, Fonts.CondensedExtraBold, ThemeColor.Ink);
        var amount = new SpannableString(total.Text);
        amount.SetSpan(new RelativeSizeSpan(0.55f), amount.Length() - 1, amount.Length(), SpanTypes.ExclusiveExclusive);
        total.SetText(amount, TextView.BufferType.Spannable);
        Add(preview, total, top: 2);

        var shares = new LinearLayout(activity)
        {
            Orientation = NativeOrientation.Horizontal,
            ImportantForAccessibility = ImportantForAccessibility.Yes,
            ContentDescription = string.Join(", ", recap.Shares.Select(share =>
                $"{share.Category.Name} {share.Share}"))
        };
        for (var index = 0; index < recap.Shares.Count; index++)
        {
            var share = recap.Shares[index];
            var segment = new NativeView(activity) { ImportantForAccessibility = ImportantForAccessibility.No };
            segment.SetBackgroundColor(ThemeColors.ResolvePalette(share.Category.ColorKey, isDark).ToPlatform());
            shares.AddView(segment, new LinearLayout.LayoutParams(0, Match, (float)share.Fraction)
            {
                LeftMargin = index == 0 ? 0 : Dp(3)
            });
        }

        preview.AddView(shares, new LinearLayout.LayoutParams(Match, Dp(7)) { TopMargin = Dp(12) });
        Add(preview, Text($"{ItalianFormat.Count(recap.ExpenseCount)} spese registrate", 13, Fonts.Regular,
            ThemeColor.Mute), top: 8);
    }

    private void NotificationOffer(LinearLayout content, ForegroundRecapSheet.NotificationOffer offer)
    {
        Heading(content, "Ti avvisiamo a inizio mese?",
            "Una notifica quando è pronto il riepilogo delle spese del mese appena finito.");
        var preview = Preview(content);
        var header = new LinearLayout(activity) { Orientation = NativeOrientation.Horizontal };
        header.SetGravity(GravityFlags.CenterVertical);
        var logo = new ImageView(activity) { ImportantForAccessibility = ImportantForAccessibility.No };
        logo.SetImageResource(isDark ? Resource.Drawable.segno_su_scuro : Resource.Drawable.segno_su_chiaro);
        header.AddView(logo, new LinearLayout.LayoutParams(Dp(18), Dp(18)) { RightMargin = Dp(7) });
        var label = Text("Centello · Esempio di notifica", 12, Fonts.Regular, ThemeColor.Mute);
        header.AddView(label, new LinearLayout.LayoutParams(0, Wrap, 1));
        Add(preview, header);

        var example = RecapSchedule.NoticeFor(offer.ExampleMonth);
        Add(preview, Text(example.Title, 16, Fonts.Bold, ThemeColor.Ink), top: 8);
        Add(preview, Text(example.Text, 14, Fonts.Regular, ThemeColor.Ink), top: 2);
    }

    private void Heading(LinearLayout content, string title, string lead)
    {
        var heading = Text(title, 24, Fonts.Bold, ThemeColor.Ink);
        ViewCompat.SetAccessibilityHeading(heading, true);
        ViewCompat.SetAccessibilityPaneTitle(content, title);
        Add(content, heading);
        var description = Text(lead, 15, Fonts.Regular, ThemeColor.Mute);
        description.SetLineSpacing(0, 1.15f);
        Add(content, description, top: 8);
    }

    private LinearLayout Preview(LinearLayout content)
    {
        var preview = Column();
        var background = Shape(ThemeColor.SurfaceRaised, 14);
        background.SetStroke(Dp(1), Color(ThemeColor.Outline));
        preview.Background = background;
        preview.SetPadding(Dp(16), Dp(14), Dp(16), Dp(14));
        Add(content, preview, top: 16, bottom: 16);
        return preview;
    }

    private void Actions(LinearLayout content, string accept, string dismiss, Action<bool> answer)
    {
        Add(content, Button(accept, true, answer));
        Add(content, Button(dismiss, false, answer), top: 2);
    }

    private NativeButton Button(string label, bool primary, Action<bool> answer)
    {
        var textColor = Color(primary ? ThemeColor.Ground : ThemeColor.Ink);
        var color = ColorStateList.ValueOf(NativeColor.Argb(0x24, textColor.R, textColor.G, textColor.B));
        var button = new NativeButton(activity)
        {
            Text = label,
            Typeface = fonts.GetTypeface(Microsoft.Maui.Font.OfSize(Fonts.Bold, 16)),
            StateListAnimator = null,
            Background = new RippleDrawable(color, primary ? Shape(ThemeColor.Ink, 32) : null, Shape(ThemeColor.Ink, 32)),
            LetterSpacing = 0
        };
        button.SetAllCaps(false);
        button.SetTextColor(textColor);
        button.SetTextSize(ComplexUnitType.Sp, 16);
        button.SetMinHeight(Dp(48));
        button.SetMinimumHeight(Dp(48));
        button.SetPadding(Dp(18), Dp(8), Dp(18), Dp(8));
        button.Click += (_, _) => answer(primary);
        return button;
    }

    private TextView Text(string value, double size, string font, ThemeColor color)
    {
        var text = new TextView(activity)
        {
            Text = value,
            Typeface = fonts.GetTypeface(Microsoft.Maui.Font.OfSize(font, size)),
            FontFeatureSettings = "tnum",
            LetterSpacing = 0
        };
        text.SetIncludeFontPadding(false);
        text.SetTextSize(ComplexUnitType.Sp, (float)size);
        text.SetTextColor(Color(color));
        return text;
    }

    private void Add(LinearLayout parent, NativeView child, int top = 0, int bottom = 0) =>
        parent.AddView(child, new LinearLayout.LayoutParams(Match, Wrap)
        {
            TopMargin = Dp(top),
            BottomMargin = Dp(bottom)
        });

    private LinearLayout Column() => new(activity) { Orientation = NativeOrientation.Vertical };

    private GradientDrawable Shape(ThemeColor fill, int radius)
    {
        var shape = new GradientDrawable();
        shape.SetColor(Color(fill));
        shape.SetCornerRadius(Dp(radius));
        return shape;
    }

    private NativeColor Color(ThemeColor color) => ThemeColors.Resolve(color, isDark).ToPlatform();

    private int Dp(int value) => (int)Math.Round(activity.ToPixels(value));
}
