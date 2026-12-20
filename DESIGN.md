---
name: Centello
description: A personal expense tracker for Android; a month you read in one glance, an expense you add in one tap.
colors:
  graphite-ground: "#141516"
  graphite-raised: "#26282B"
  graphite-selected: "#333435"
  warm-white-ink: "#F4F4F0"
  signal-grey-mute: "#A0A3A9"
  hairline: "#2A2C2F"
  outline: "#3A3D41"
  chart-bar: "#55585E"
  pace-periwinkle: "#8FA8FF"
  accent-coral: "#FF8A7A"
  alert: "#FF8A7A"
  positive-container: "#16302A"
  on-positive-container: "#7FD6A8"
  tile-ink: "#141516"
  scrim: "#80000000"
  paper-ground-light: "#FAFAF8"
  paper-raised-light: "#EFEFEA"
  paper-selected-light: "#E3E3E2"
  ink-light: "#16161A"
  mute-light: "#62626A"
  hairline-light: "#E4E4DF"
  outline-light: "#DCDCD6"
  chart-bar-light: "#C9C9C3"
  pace-light: "#1F4FD8"
  accent-light: "#E0503D"
  alert-light: "#C8261A"
  positive-container-light: "#E3F2EA"
  on-positive-container-light: "#0B5A3D"
  tile-ink-light: "#16161A"
  category-coral: "#FF8A7A"
  category-peri: "#8EA6FF"
  category-butter: "#F5D06B"
  category-mint: "#6ED3A6"
  category-lilac: "#D4A8F0"
  category-sky: "#8FD0F0"
  category-grey: "#8A8D93"
  category-coral-light: "#F47A68"
  category-peri-light: "#7C95F2"
  category-butter-light: "#EDC14F"
  category-mint-light: "#57C493"
  category-lilac-light: "#C597E6"
  category-sky-light: "#79C2E6"
  category-grey-light: "#9A9DA3"
typography:
  display-total:
    fontFamily: "Archivo Condensed ExtraBold, Archivo, sans-serif"
    fontSize: "68px"
    fontWeight: 800
    lineHeight: 1
    fontFeature: "tnum"
  display-amount-entry:
    fontFamily: "Archivo Condensed ExtraBold, Archivo, sans-serif"
    fontSize: "60px"
    fontWeight: 800
    fontFeature: "tnum"
  display-summary:
    fontFamily: "Archivo Condensed ExtraBold, Archivo, sans-serif"
    fontSize: "48px"
    fontWeight: 800
    lineHeight: 1
    fontFeature: "tnum"
  title-large:
    fontFamily: "Archivo, sans-serif"
    fontSize: "20px"
    fontWeight: 700
    lineHeight: 1.25
    fontFeature: "tnum"
  section-title:
    fontFamily: "Archivo, sans-serif"
    fontSize: "18px"
    fontWeight: 700
    fontFeature: "tnum"
  title-medium:
    fontFamily: "Archivo, sans-serif"
    fontSize: "16px"
    fontWeight: 600
    lineHeight: 1.25
    fontFeature: "tnum"
  amount:
    fontFamily: "Archivo, sans-serif"
    fontSize: "16px"
    fontWeight: 700
    fontFeature: "tnum"
  body-large:
    fontFamily: "Archivo, sans-serif"
    fontSize: "16px"
    fontWeight: 400
    lineHeight: 1.4
    fontFeature: "tnum"
  lead:
    fontFamily: "Archivo, sans-serif"
    fontSize: "15px"
    fontWeight: 400
    lineHeight: 1.3
    fontFeature: "tnum"
  body:
    fontFamily: "Archivo, sans-serif"
    fontSize: "14px"
    fontWeight: 400
    lineHeight: 1.4
    fontFeature: "tnum"
  label:
    fontFamily: "Archivo, sans-serif"
    fontSize: "14px"
    fontWeight: 600
    fontFeature: "tnum"
  caption:
    fontFamily: "Archivo, sans-serif"
    fontSize: "13px"
    fontWeight: 400
    fontFeature: "tnum"
  body-small:
    fontFamily: "Archivo, sans-serif"
    fontSize: "12px"
    fontWeight: 400
    lineHeight: 1.3
    fontFeature: "tnum"
  icon:
    fontFamily: "Material Symbols Rounded (Filled)"
    fontSize: "24px"
rounded:
  none: "0px"
  field: "4px"
  chip: "8px"
  container: "12px"
  card: "16px"
  sheet: "28px"
  pill: "9999px"
spacing:
  hairline: "1px"
  gap-chart: "3px"
  xs: "4px"
  sm: "6px"
  md: "8px"
  lg: "12px"
  row-gap: "14px"
  xl: "16px"
  gutter: "24px"
  empty-top: "56px"
components:
  button-primary:
    backgroundColor: "{colors.warm-white-ink}"
    textColor: "{colors.graphite-ground}"
    typography: "{typography.title-medium}"
    rounded: "{rounded.pill}"
    padding: "0 24px"
    height: "56px"
  button-filled:
    backgroundColor: "{colors.warm-white-ink}"
    textColor: "{colors.graphite-ground}"
    typography: "{typography.amount}"
    rounded: "{rounded.pill}"
    padding: "0 24px"
    height: "48px"
  button-outlined:
    backgroundColor: "transparent"
    textColor: "{colors.warm-white-ink}"
    typography: "{typography.amount}"
    rounded: "{rounded.pill}"
    padding: "0 24px"
    height: "48px"
  button-tonal:
    backgroundColor: "{colors.graphite-raised}"
    textColor: "{colors.warm-white-ink}"
    typography: "{typography.amount}"
    rounded: "{rounded.pill}"
    padding: "0 24px"
    height: "48px"
  button-danger-outlined:
    backgroundColor: "transparent"
    textColor: "{colors.alert}"
    rounded: "{rounded.pill}"
    padding: "0 24px"
    height: "48px"
  button-text:
    backgroundColor: "transparent"
    textColor: "{colors.warm-white-ink}"
    typography: "{typography.label}"
    padding: "8px 12px"
    height: "48px"
  fab-extended:
    backgroundColor: "{colors.graphite-raised}"
    textColor: "{colors.warm-white-ink}"
    typography: "{typography.amount}"
    rounded: "{rounded.pill}"
    padding: "0 20px 0 16px"
    height: "56px"
  split-pill:
    backgroundColor: "{colors.graphite-raised}"
    textColor: "{colors.warm-white-ink}"
    rounded: "{rounded.pill}"
    height: "60px"
  chip:
    backgroundColor: "transparent"
    textColor: "{colors.warm-white-ink}"
    typography: "{typography.label}"
    rounded: "{rounded.chip}"
    padding: "0 12px"
    height: "32px"
  chip-selected:
    backgroundColor: "{colors.graphite-selected}"
    textColor: "{colors.warm-white-ink}"
    rounded: "{rounded.chip}"
    height: "32px"
  segmented:
    backgroundColor: "transparent"
    textColor: "{colors.warm-white-ink}"
    typography: "{typography.label}"
    rounded: "{rounded.pill}"
    height: "40px"
  segmented-selected:
    backgroundColor: "{colors.graphite-selected}"
    textColor: "{colors.warm-white-ink}"
  text-field:
    backgroundColor: "transparent"
    textColor: "{colors.warm-white-ink}"
    typography: "{typography.body-large}"
    rounded: "{rounded.field}"
    padding: "0 16px"
    height: "56px"
  category-tile:
    backgroundColor: "{colors.category-coral}"
    textColor: "{colors.tile-ink}"
    rounded: "{rounded.none}"
    size: "36px"
  expense-row:
    textColor: "{colors.warm-white-ink}"
    typography: "{typography.title-medium}"
    height: "58px"
  surface-card:
    backgroundColor: "{colors.graphite-ground}"
    rounded: "{rounded.card}"
    padding: "18px"
  info-card:
    backgroundColor: "{colors.graphite-raised}"
    rounded: "{rounded.container}"
    padding: "16px"
  menu-surface:
    backgroundColor: "{colors.graphite-raised}"
    rounded: "{rounded.field}"
    padding: "8px 0"
    width: "220px"
  bottom-sheet:
    backgroundColor: "{colors.graphite-ground}"
    rounded: "{rounded.sheet}"
    padding: "24px 24px 28px 24px"
  comparison-chip:
    backgroundColor: "{colors.graphite-raised}"
    textColor: "{colors.warm-white-ink}"
    typography: "{typography.label}"
    padding: "0 10px 0 6px"
    height: "26px"
  comparison-chip-lower:
    backgroundColor: "{colors.positive-container}"
    textColor: "{colors.on-positive-container}"
---

# Design System: Centello

## Overview

**Creative North Star: "Industrial Graphics on Graphite"**

Centello reads like a piece of Italian industrial graphics (the Olivetti and Pintori school) printed on the graphite of a station departure board. The ground is a near-black graphite, type is a warm white, and everything that carries meaning is flat: flat pastel inks for categories, flat bars for days, a flat line for the month. Nothing floats, nothing glows, nothing has a shadow. Depth comes from one raised graphite tone and 1dp hairlines.

The system is dense but quiet. One condensed extra-bold numeral (the month's total) is the loudest thing on any screen; everything else is Archivo at body sizes in ink or mute grey, with tabular figures so every amount lines up. Colour is reserved: the category palette belongs to categories alone, and a single coral marks the act of adding an expense. Dark is the reference scheme; light is a paper twin with the same roles, and both follow the system setting.

This is a native Android app (.NET MAUI) that supports portrait and phone landscape. All measures below are dp (sizes in sp for text); the frontmatter writes them as px for tool compatibility. It replaced an earlier green Material 3 look: tonal Material cards, progress bars over lists of category cards and Material colour roles are not part of this world.

**Key Characteristics:**
- Graphite ground (dark reference) or warm paper (light), no shadows anywhere.
- Archivo throughout, Archivo Condensed ExtraBold only for money shown at display size, tabular figures everywhere.
- Seven flat pastel category inks, each a dark glyph on a square tile; the app suggests one, the user picks from the six chromatic ones.
- Charts are hard-edged flat fills with 3dp gaps (2dp between the pace chart's slots), antialiasing off.
- Actions are pills; selection is an ink ring plus a selected fill, never a colour swap.

## Colors

A graphite-and-warm-white neutral world, one coral accent, and a seven-slot pastel palette that only categories may wear. Every colour has a dark and a light value; the dark one is the reference and the `-light` sibling in the frontmatter is its paper-scheme twin. `ThemeTokens` (`src/Centello.Application/Appearance/ThemeTokens.cs`) is the only colour table in the app: `ThemeColors.cs` reads it for MAUI, and the `@color/theme_*` resources the widgets use are generated from it and held to it by a test. `CategoryPalette.cs` is the only palette.

### Primary
- **Signal Coral** (`accent-coral`, light `accent-light`): the add action. The plus of "Aggiungi spesa", the microphone and camera in the split pill, the plus on the extended FAB and tonal button, the on-state of a switch. It marks the one thing the app exists for.

### Secondary
- **Pace Periwinkle** (`pace-periwinkle`, light `pace-light`): the dashed daily-average line of the home spend chart and its label "media per restare nel budget". Used nowhere else: the Insight charts draw their previous-period line in ink.

### Tertiary
- **Alert** (`alert`, light `alert-light`): errors, inline field errors, the destructive outlined button, and an over-budget category in the home key. In dark it shares the coral hue; in light it deepens to a true red (#C8261A) so it never reads as the accent.
- **Positive container / on-positive** (`positive-container`, `on-positive-container`): only for good news: the comparison chip when this month is lower than the last, the confirmation row of an active voice entry key, and the "Fatto" card of a finished restore.

### Neutral
- **Graphite Ground** (`graphite-ground`, light `paper-ground-light`): every page, the shell, the tab bar, bottom sheets, and the backing of labels that sit over chart bars.
- **Raised Graphite** (`graphite-raised`, light `paper-raised-light`): the one raised tone: split pill, extended FAB, tonal button, menus, info cards, comparison chip, badges.
- **Selected** (`graphite-selected`, light `paper-selected-light`): the fill under a selected chip, segment or picker cell.
- **Warm White Ink** (`warm-white-ink`, light `ink-light`): primary text, icons, filled buttons, today's bar, focus and selection rings, and in Insight the previous-period line, the gap marker, and the prior-share marker.
- **Mute** (`signal-grey-mute`, light `mute-light`): secondary text, captions, helper text, unselected tabs, field outlines at rest, empty-state glyphs, and the automatic part of the pace chart's bars.
- **Hairline** (`hairline`, light `hairline-light`): 1dp row dividers, card strokes, future-day stubs, read-only field outlines.
- **Outline** (`outline`, light `outline-light`): strokes of raised surfaces (pill, FAB, menu, unselected chip), the split pill's divider, and the pace chart's budget hairline.
- **Chart Bar** (`chart-bar`, light `chart-bar-light`): past days in the spend chart and the pace chart's bars.
- **Tile Ink** (`tile-ink`, light `tile-ink-light`): the dark glyph on a category tile, in both schemes.
- **Scrim** (`scrim`): 50% black behind a bottom sheet.

### Category palette
Slots, stored by key in `Categories.Color`: coral (Corallo), peri (Pervinca), butter (Burro), mint (Menta), lilac (Lilla), sky (Celeste), and grey (Grigio). The six chromatic slots are a little deeper in the light scheme; grey is the fallback for a missing or unknown key.

**The Category Owns Its Ink Rule.** Palette colours appear only where a category is shown: its tile, its swatch in a key, its segment of the category line, its budget progress bar, and its share and change bars in Insight. The one exception is the recap story, where a card about a category is painted in that category's full-bleed ink (see Recap story). Interface chrome never borrows a palette colour, and a palette colour never carries interface meaning.

**The App Suggests the Colour Rule.** A new category opens with the chromatic slot the fewest active categories hold (first in palette order on a tie) already selected, and the user may pick any of the six chromatic slots instead. Grey is never offered; it only shows a missing or legacy colour, which an edit keeps until the user picks a palette colour.

**The One Coral Rule.** Coral as an interface colour means "add an expense". Do not use it for emphasis, links or decoration.

## Typography

**Display Font:** Archivo Condensed ExtraBold (with Archivo)
**Body Font:** Archivo Regular, SemiBold and Bold
**Icon Font:** Material Symbols Rounded, filled

**Character:** A grotesque with industrial bones: the condensed extra-bold numeral has the weight of printed signage, and the regular cut stays plain and legible at 12 to 16sp. Hierarchy comes from size and weight, never from case or tracking.

### Hierarchy
- **Display total** (800, 68sp, line height 1): the month's total on the home, with the euro sign at 38sp after an 18sp space. Negative margins take back Android's font padding.
- **Display amount entry** (800, 60sp, euro sign at 34sp): the amount field of the expense editor, over a 2dp underline.
- **Display summary** (800, 48sp, line height 1): the total in a category detail.
- **Title large** (700, 20sp, 1.25): every page title in its top row (tab pages at the 24dp gutter, pushed pages after the back button) and bottom-sheet titles. There is no larger heading level.
- **Section title** (700, 18sp): "Ultime spese" and other section heads.
- **Title medium** (600, 16sp, 1.25): row titles (an expense row's category name).
- **Amount** (700, 16sp): the amount at the end of a row; also the face of 48dp buttons.
- **Body large** (400, 16sp, 1.4, mute): the budget sentence under the total, with its key figure in bold ink.
- **Lead** (400, 15sp, 1.3, mute): introductory sentences.
- **Body** (400, 14sp, 1.4): default text.
- **Label** (600, 14sp): chips, segments, field labels, the comparison chip.
- **Caption** (400, 13sp, mute): row details, the category key.
- **Body small** (400, 12sp, 1.3, mute): helper text, chart axis labels.

**The Tabular Figures Rule.** Every label, entry and button turns on Archivo's `tnum` (set by the Android handlers in `TabularFigures.cs`). Amounts must align in columns; never ship a text surface that bypasses it.

**The One Loud Numeral Rule.** Archivo Condensed ExtraBold is for money at display size only: the total, the summary, the amount being typed. It is never a heading face.

**The Large Text Rule.** Every page must read at the largest system font (200%) on a 360dp phone, and on a 320dp one with the largest display size: no text cut without an ellipsis, no figure lost, no overlap. Heights are minimums (an expense row is 58dp at least, a chip 32dp, a button 48dp), and text wraps or ends in an ellipsis inside the width it is given, never in a stack that measures it with no limit. A row that ends in an amount (`TrailingValueLayout`) moves the amount under its text when the text would keep less than 120dp. Glyphs, the display numerals (the total, a summary, the amount being typed) and the words inside charts keep their drawn size, since a box or a column is built around them; a chart carries its words in its description.

**The No Small Caps Rule.** No uppercase labels, no letter-spacing, no kickers above titles. A section is named by its title in sentence case.

## Layout

In portrait, pages use a single column with a 24dp side gutter. The home is a top row at least 56dp high (the period switcher: month in bold, year in regular mute, previous and next arrows as 48dp buttons, and a 24dp magnifier in a 48dp target with the same ink as the arrows), a scrolling middle, and a bottom dock holding the split pill with 24dp side and 12dp vertical margins, above the four-tab navigation bar (`Oggi`, `Insight`, `Categorie`, `Impostazioni`). The search target opens **Spese** in search mode with the search field focused and the keyboard open.

In phone landscape, the four root tabs use a left navigation rail. Browsing pages and editors use the available width for panes, and the recap story and launcher entry panel adapt to the shorter viewport.

Lists are rows, not cards: an expense row is 58dp at least (36dp tile, 14dp gap, title over caption, amount right-aligned) with a 1dp hairline under it; a settings row is at least 64dp with the same 36/14 rhythm. Empty states are centred stacks with 32dp sides and 56dp of top room under a 40sp mute glyph. Form field labels start 24dp below what is above them.

The spacing rhythm is 4, 6, 8, 12, 14, 16, 24dp, with 3dp gaps inside charts (2dp between the 31 slots of the pace chart). Every touch target is at least 48 by 48dp; where a visual element is smaller (a 32dp chip, a key item, the "Vedi tutte" link) padding makes up the target and negative margins give the room back, so the visual rhythm is not loosened to fit the finger.

**The Rows Not Cards Rule.** Collections are hairline-divided rows on the ground. A bordered card is for an isolated message (an error, a note), not for list items.

## Elevation & Depth

Flat by construction: there is no shadow in the codebase. Depth is tonal and linear: the ground, one raised graphite tone for floating or interactive surfaces, a 1dp outline around those surfaces, and 1dp hairlines between rows. A bottom sheet separates from the page with a 50% scrim, not a shadow.

**The Graphite Ground Rule.** No shadows, no blur, no glow, no gradients. If a surface needs to stand forward, it takes the raised tone and an outline stroke.

## Shapes

Two families that never mix: pills for what you press, and square or barely rounded geometry for what you read.

- **Pills** (radius = half the height): primary button 56dp, filled and outlined buttons 48dp, extended FAB 56dp, split pill 60dp, segmented control 40dp, listening toast 36dp, the Aggiungi widget's pill.
- **Square** (0): category tiles, category line segments, chart bars, fraction bars, palette swatches.
- **Field** (4dp): text and date fields, menus.
- **Chip** (8dp): choice chips.
- **Container** (12dp): info cards and category picker cells.
- **Card** (16dp): the bordered surface card.
- **Sheet** (28dp top corners only): bottom sheets.
- **Widget** (24dp, or the launcher's own corner on Android 12 and later): the surface of Il mese, Scorciatoie, Il ritmo, and Budget per categoria.

**The Hard Edge Rule.** Data graphics are drawn with antialiasing off, flat fills and 3dp gaps (2dp between days in a category's bars and between the pace chart's slots). Small values keep a visible minimum (2dp sliver, 4dp future stub) instead of vanishing.

## Components

### Buttons
Confident ink pills, no elevation.
- **Shape:** full pill (radius half the height).
- **Primary:** ink fill, ground text, Archivo Bold 17sp, 56dp high, 24dp sides: the docked action of a full-screen editor.
- **Filled:** the same at 48dp and 16sp: the main action of a form that is not docked.
- **Outlined:** transparent, 1dp mute stroke, ink Bold 16sp, 48dp. **Danger outlined** swaps stroke and text to alert; it is the confirm button of an irreversible action ("Sostituisci i dati del telefono" on Ripristina backup), paired with a plain outlined escape ("Scegli un altro file").
- **Tonal:** raised fill, outline stroke, coral plus glyph: the one action of an empty page.
- **Text:** transparent, ink SemiBold, 48dp minimum.
- **Icon:** 48dp square, 24sp glyph in ink; disabled at 30% opacity.
- **Disabled.** A disabled primary button drops to 38% opacity.

### Split pill (signature)
The home's bottom dock: one 60dp raised pill with an outline stroke, "+ Aggiungi spesa" (coral plus, Bold 17sp ink) filling the left, and two 64dp icon segments on the right, each behind a 1dp outline divider: the coral microphone and the coral camera (26sp). Tap the microphone to start recording. The same button shows a stop icon, and the hint "In registrazione · Tocca per fermare" appears above it. Tap again to prepare a draft for review. Recording stops automatically after 20 seconds. Tapping the camera opens a menu above it (the menu surface below, 48dp rows with a 22sp glyph and a SemiBold 16sp label): "Scatta una foto" (Android 13 and later only), "Scegli dalla galleria", "Scegli un PDF". On first run, the plus opens the manual expense editor, where the user can create a category. The microphone and camera require an active category. Once a category is available, tapping either segment with assisted drafts off offers to open Settings. The **Bozze assistite** switch opens a disclosure before enabling assisted drafts.

### Home screen widgets (signature)
Five launcher widgets use the app's flat surfaces and Archivo type.

- **Aggiungi** (resizable in both directions): four shapes chosen by its size and the measured width of its words (`AddWidgetShapes.Of`). 2x1: the coral plus and microphone. 3x1: plus, microphone and camera as icons. 4x1: a raised pill with the coral plus, "Aggiungi spesa" and a divider, then the coral microphone and camera, as Oggi's dock. 4x2: a full-width "Aggiungi spesa" pill over "A voce" and "Da foto".
- **Scorciatoie** (4x1): the four categories used most in the last 30 days (by count) as tiles with their name, then "Altra" for any other; each opens the editor on that category.
- **Il mese** (2x2, resizable to 3x2, 2x3 and 3x3): the month (with the year when it fits beside it), the total in the condensed numeral, the remaining budget, a short comparison chip, the category line and, when there is one, the over-budget category. The size the launcher reports sets its shape (`MonthWidgetShapes`): the tightest padding and the smallest total on a 2x2, a larger total when wide. Then the rows that fit are drawn, in this order of loss: the chip goes first, then the alert shrinks from its full sentence to one line cut with an ellipsis, then the category line goes and, last, the alert (the category line comes back when only one of the two fits); the month, the total and the budget sentence always stay.
- **Il ritmo** (4x2): the full comparison chip, a round coral plus and Oggi's daily chart with its pace line ("27 € al giorno").
- **Budget per categoria** targets a 3 × 2 launcher grid and resizes in both directions. It shows the current month and as many complete category rows as fit. The first three rows keep compact spacing; extra rows use more vertical room with even spacing. Rows follow the order on Today. Each uses a 24dp category tile. Budgeted rows include a 2dp progress bar and an alert glyph with a negative amount when over budget. When the month has no eligible rows, the widget reads "Nessuna categoria da mostrare". Tap it to open **Oggi**.

Tapping a widget opens the app on the matching screen; an editor opened from a widget returns to the launcher when it is saved or closed. The gallery and the PDF stay inside Oggi.

**The Widget Words Are Pictures Rule.** Launchers ignore the app's font resources, so no widget word is a TextView. Every word is drawn in Archivo with tabular figures as a single-colour mask that the layout tints with its `@color/theme_*` colour, like the glyphs; a text with two colours (the budget sentence with its bold ink amount) is drawn twice, light and dark, and the launcher shows the copy that matches its scheme. Each image carries the same words as its description. Widget text therefore does not follow the system font size.

**The Theme Resources Rule.** Widget layouts take colours only from `@color/theme_*`, generated from `ThemeTokens` in `src/Centello.App/Platforms/Android/Resources/values/` and `src/Centello.App/Platforms/Android/Resources/values-night/`, so a widget switches between light and dark with the launcher while the app is not running. Data graphics keep the hard-edge rules of the Home.

### Entry panel (signature)
The sheet opened from the Aggiungi microphone or camera, or from the "Spesa a voce" and "Spesa da foto" shortcuts: translucent, over the launcher, on the scrim. `PanelActivity` hosts voice (`Dictation`) or photo (`PhotoReading`), and `PanelFaces.Of` holds every word it shows.
- **Voice:** starts listening at once. A second tap on the microphone sends; so does reaching 20 seconds. "Annulla", a tap outside, Back or leaving the panel cancels. Oggi also stops recording automatically after 20 seconds.
- **Photo:** the camera opens at once (the gallery below Android 13), after the same camera consent as Oggi. The panel stays alive behind the camera, then shows the reading face ("Lettura della foto", a progress bar and the privacy line) over the launcher. "Annulla" or backing out of the camera closes it. If Android ended the process behind the camera, the sheet says "La foto non è arrivata a Centello. Riprova.".
- **No key:** the sheet gives the missing-key sentence of its source and "Apri impostazioni".

The draft then opens in the expense editor, as it does from Oggi.

### Launcher shortcuts (signature)
The long-press menu of the app icon, all dynamic: "Nuova spesa", "Spesa a voce", "Spesa da foto" and "Spesa in" the category most used in the last 30 days (absent with no category). The ways are drawn graphite with a coral glyph; the category takes its palette colour with its glyph in tile ink, like its tile. `HomeScreen` publishes them on every store change and when the app window activates, also with no widget installed, so they appear after the first launch after install. Each can be pinned. With no category every entry opens Oggi (`HomeScreenData.Admit`).

### Extended FAB
Raised fill, outline stroke, coral plus, Bold 16sp ink, 56dp pill: the action that floats over a list.

### Chips
- **Style:** 32dp high inside a 48dp target, 8dp radius, transparent with a 1dp outline stroke, SemiBold 14sp ink, 12dp sides.
- **Leading:** a 24dp category tile, a 10dp palette dot, its own glyph, or a check when selected.
- **Selected:** 2dp ink ring and the selected fill; padding shrinks by the extra unit so the text never moves.

### Segmented control
40dp pill with a 1dp mute stroke and 1dp mute dividers; the chosen segment takes the selected fill and an 18sp check before its SemiBold label.

### Cards / Containers
- **Surface card:** ground fill, 1dp hairline stroke, 16dp radius, 18dp padding: errors and notes.
- **Info card:** raised fill, no stroke, 12dp radius, 16dp padding.
- **Menu surface:** raised fill, outline stroke, 4dp radius, 8dp vertical padding, 220dp minimum width.
- **Bottom sheet:** ground fill, 28dp top corners, 24dp sides, over the scrim. The reading sheet is shared by voice, photo and PDF ("Inserimento vocale", "Lettura della foto", "Lettura del PDF"): title, a progress bar and one privacy line (for example "Foto inviata a Google per preparare la bozza").

### Inputs / Fields
- **Style:** outlined box, 4dp radius, 56dp, transparent fill, 16sp text, 16dp sides; the SemiBold 12sp label sits on the top edge with a ground-coloured backing.
- **Focus:** the stroke and label turn ink and the stroke widens to 2dp; padding compensates so the text does not move.
- **Error:** stroke and label turn alert; an inline error (alert glyph and 13sp alert text) appears under the field and the first error of a form scrolls into view.
- **Read-only:** hairline stroke.
- **Amount field:** no box; the condensed 60sp numeral over a 2dp underline.

### Navigation
In portrait, the Shell tab bar sits on the ground with no navigation bar above pages. In phone landscape, a left rail replaces the tab bar. Selected tabs and titles use ink; unselected tabs use mute. The period switcher (month, year, arrows) is the top of the home and Insight.

### Settings rows
`SettingsRow` has a `Kind`: **Info** (not tappable, no arrow), **Action** (tappable, runs in place, no arrow) and **Navigation** (tappable, trailing arrow, "Apri" as the accessibility hint). "Backup ed export" in `Dati` is a Navigation row to a pushed page of three titled sections ("Account Google", "File di backup", "Foglio di calcolo") that mixes all three kinds, with a note under the Info row. A finished save answers with a snackbar ("Salvato in Download: <name>"), not a page.

**Toggle** rows (the `Notifiche` section's "Riepilogo del mese") carry a switch at the end and change in place.

### Edge-to-edge lists
A pushed list page (Spese, a category's page, Pagamenti regolari, Backup ed export, Ripristina backup, Licenze) draws under the transparent navigation bar: its list scrolls behind the gesture handle and ends above it, never on a hard line. The page takes only the top and side insets (`EdgeToEdgePage`, root grid `EdgeToEdgeRoot`); the bottom inset is taken by the scrolling content, as `ListScroll` on a scroll view and the `ListEnd` footer on a collection, and by what floats over the list, such as the Nuovo pagamento button.

### Category tile (signature)
A square (0 radius) tile in the category's palette ink, with a filled Material Symbols Rounded glyph in tile ink at 58% of the tile size. 36dp in rows, 48dp in the icon picker, 56dp as the editor's preview, 24dp inside chips. In the icon picker an unselected tile is neutral: the raised tone with a Mute glyph, so it reads as an icon on offer. Only the selected tile wears the category's ink, with the tile-ink glyph, inside its ring. The catalog holds 31 icons plus the "Altro" fallback; unknown keys fall back to "more" and grey.

### Category line (signature)
A full-width 14dp line under the home total: one flat segment per category, as wide as its share of spending, 3dp gaps, a 2dp minimum. Below it, a key on one line, never wrapped: 10dp swatch and 13sp caption per category, each opening its category. Over-budget categories come first (the furthest over first), then the others by spending; the key shows as many whole items as fit the width and drops the rest whole, never clipping one. A screen reader still hears every category in the line's description.

### Over-budget mark
In the home key, an over-budget category gets the filled Error glyph at 14sp in alert before its name, and the name turns alert in SemiBold. In the Categorie list the row gets the same glyph (16sp, alert) before its name, and its accessibility description adds "oltre il budget". On a category's page the budget sentence takes the home wording ("Hai superato il budget di 28,50 € su 150") in SemiBold alert after a 20sp Error glyph. The mark is the glyph plus the colour, not a word.

The category detail total, chart, and expense list follow the selected tag filter for the period. A filtered total shows **Totale ·** followed by the chip label. The budget sentence appears only for **Tutti**.

### Category budgets on Today

**Per categoria** sits below the spending chart and **Vedi ultime spese**. Budgeted active categories come first, including those with zero spending. Unbudgeted active categories appear when they have spending. Within each group, rows are ordered by spending, highest first. Each row opens the category for the selected period.

A row uses a 36dp category tile and a hairline divider. A budgeted row shows the balance, spending against the limit, and a 4dp progress bar in the category colour. The progress bar caps at the limit. The alert glyph and amount show an overshoot. An unbudgeted row shows the amount spent.

### Yearly spend chart (signature)
The monthly **Oggi** view has no daily expense chart. In the yearly view, monthly bars show spending across the year. **Il ritmo** keeps the daily chart for the current month: 104dp of bars plus 22dp of headroom, past days in chart-bar grey, today in ink, future days as 4dp hairline stubs, a 1.5dp dashed periwinkle pace line (4dp dash, 3dp gap) with its SemiBold 12sp label on a ground backing, and 12sp axis labels (start and end in mute, today's label in bold ink, the end labels giving way when it would touch them).

### Pace chart (signature)
The **Andamento** option in Insight shows cumulative spending for the selected month or year. One slot per day (31) or month (12), 148dp of plot plus 22dp of headroom for labels, 2dp between slots. Each past slot is a cumulative bar in chart-bar grey. The automatic part (recurring payments) sits at its foot in mute, under a 2dp ground band, so the two read as separate pieces. Today is an ink bar, future slots are 4dp hairline stubs, and a slot with spending never draws thinner than 2dp.

The previous period is a 2dp dashed ink step line (4dp dash, 3dp gap) on the same scale, with its closing amount in 12sp mute on a ground backing. The budget is a 1dp outline hairline with its 12sp mute label. The gap at today is a 2dp ink marker beside today's slot. It spans the compared total and the spent total, with the euro difference in Bold 13sp ink over a 12sp mute caption. The axis is 12sp: start and end in mute, today in bold ink, the end labels giving way when it would touch them. Below it comes a key of 10dp swatches (a 14dp dashed one for the previous period) and 13sp mute names, each amount in SemiBold ink.

### Category comparison in Insight

Insight opens with a compact date range and total. **Dove sono finiti i soldi?** follows with a headline based on the spending in the selected period. Up to three leading categories show their spending and share. The bar uses the category colour. An ink marker shows the share for the comparable period when that period has spending.

The composition shows up to three category share rows. **Mostra un’altra categoria** or **Mostra altre N categorie** appends the remaining rows in spending order, each with its amount, share bar and previous-period marker when available. **Mostra solo le prime 3** collapses the list. Tapping a named category opens its detail for the selected period.

The lower section switches independently between **Andamento**, which opens by default for the selected period, and **Per categoria**. **Per categoria** shows signed euro changes on horizontal bars with a shared zero marker, ordered by decreasing absolute euro difference. Equal magnitudes keep their prior category order. Increases extend right and decreases extend left.

### Recap story (signature)
The full-screen story of a closed month or year ("Il tuo novembre", "Il tuo 2026"), pushed over Insight with no tab bar. It is the one place the palette leaves its tiles: a card about a category fills the whole screen with that category's ink under tile-ink text. Coral never paints a card (coral means "add an expense"), so a coral category's card stays on the graphite ground and keeps its ink in tile and bars.
- **Progress:** one segment per card at the top, filling over 7 seconds, then the next card. Holding pauses; a tap on the left or right side goes back or forward; the summary card stops and does not advance. With a screen reader active, previous and next buttons replace timed playback and focus moves to the card title.
- **Type:** the card numeral is Archivo Condensed ExtraBold at 76sp for a total and 56sp for any other amount (euro sign 40sp and 30sp, after a thin space), a 30sp Bold headline for the verdict and a 17sp mute lead; the One Loud Numeral Rule holds. Cards set their own ink, since a card can sit on a category colour.
- **System bars:** the status and navigation bars follow the surface of the card on screen (`IStoryBars`, `SystemBars`) and return to the app's own when the story closes.
- **Content:** each card says one thing and appears only when the period has enough to say it; thresholds live in `RecapRules`.

### Foreground recap sheets
On the first normal app opening on a month's first local calendar day, an eligible previous-month recap appears in a native Android bottom sheet. It previews the period title, total, category-share strip and expense count; `Apri il riepilogo` opens the story and `Chiudi` dismisses it. That whole day is reserved for the recap. If one was available, the notification invitation can appear at the first normal app opening on a later local calendar day, only when notifications are not enabled, Android permission is not already granted and the choice is undecided. If no recap is available, the invitation can appear at the first normal app opening. It appears once and previews the notification, with `Attiva notifiche` or `Non ora`. Enabling requests Android notification permission when needed; the Settings toggle can later turn notifications off or on, and when permission is blocked an `Apri impostazioni Android` action appears. The sheet uses the app's current light or dark theme, a 28dp top corner radius, and 48dp action targets.

### Comparison chip
26dp raised chip for the month overview widgets: an arrow glyph (east, north-east or south-east) and a SemiBold label. When spending is lower than last month it takes the positive container and on-positive text.

### Picker cells
Category grid: four columns of tile and 12sp name in a 76dp cell with 12dp radius; the selected cell takes a 2dp ink ring and the selected fill. Ring cells (icon and colour pickers) reserve 5dp of room (3dp gap and 2dp ring) so choosing never moves the pictures.

### Colour picker
The category's colour in the editor, under a "Colore" field label between the name and the icon picker. The six chromatic slots, never grey, as 40dp square swatches (0 radius) in ring cells. They sit in one row with the first on the left gutter, the last on the right gutter and equal gaps between, so the row lines up with the six columns of the icon grid below. The chosen swatch takes the 2dp ink ring. Each cell is described by the colour's Italian name and, when chosen, "Selezionato". While creating a category, a 13sp Mute caption under the row says "Consigliato il colore usato da meno categorie." and the suggestion starts selected; when editing there is no caption. Choosing a colour repaints the preview tile and the selected icon at once. An archived category shows neither picker.

## Do's and Don'ts

### Do:
- **Do** take every colour from `ThemeTokens` (through `ThemeColors`, or `@color/theme_*` on a widget) and `CategoryPalette`; give each new token a dark and a light value, with dark as the reference.
- **Do** keep pages on the graphite ground with a 24dp gutter, and separate list rows with 1dp hairlines.
- **Do** show a category as its square tile (dark glyph on its pastel ink) wherever it appears in a list, and in the editor's icon picker only for the selected icon, the others staying neutral.
- **Do** suggest the least-used chromatic slot for a new category by preselecting it, and let the user pick another of the six.
- **Do** mark selection and focus with a 2dp ink ring and compensating padding, so nothing shifts.
- **Do** keep every touch target at least 48 by 48dp, using padding and negative margins rather than enlarging the visual.
- **Do** pair every glyph with text or an accessibility description; tile and chip glyphs stay out of the accessibility tree and the container carries the label.
- **Do** mark an over-budget category with the alert Error glyph and alert colour, not with a word.

### Don't:
- **Don't** use shadows, blur, glows or gradients; raise a surface with the raised tone and an outline instead.
- **Don't** use palette colours for interface chrome, or coral for anything but the add action.
- **Don't** offer grey as a choice for a category, and don't paint every icon in the picker with the category's colour.
- **Don't** wrap list items in cards, or bring back tonal Material cards and progress bars over category card lists.
- **Don't** use Archivo Condensed ExtraBold for headings, or any face outside Archivo and Material Symbols Rounded.
- **Don't** add uppercase labels, letter-spacing, or kickers above titles.
- **Don't** round chart bars, line segments or category tiles, or draw data graphics with antialiased gaps.
- **Don't** redraw or recolour the logo: the mark (a warm-white C ring with a coral segment, `docs/brand/`) is supplied by the owner.
