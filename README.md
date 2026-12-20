# Centello

Centello is a simple Android expense tracker built with .NET MAUI, designed and developed by Christian Capoccetti. The product research, the design, the architecture and the structure of the code are the author's own work; AI coding assistants were used as tools to write and review the implementation under the author's direction. Its goal is to make expense entry quick while keeping the expense database on the device; the optional voice, photo and PDF entry sends the content you choose to Google through Firebase AI Logic.

## Features

- **Oggi** shows total spending, the overall budget balance, and a category breakdown. The monthly view has no daily expense chart; the yearly view shows monthly bars. **Vedi ultime spese** opens expense history for the selected month. The magnifier opens **Spese** with search across all months. Search matches partial text in notes, categories and tags, and category, tag, month or year filters work without text. Filtered results show daily totals newest first. Clearing the text keeps the filters; clearing all filters returns to the original Oggi period. The add button supports manual entry, voice, photos, and PDFs.
- Add, edit and delete expenses with an amount, date, category, optional tag and optional note. The `Spese` screen lists monthly history or searches across all months.
- Create, edit, archive and restore categories with optional monthly budgets, and tags within a category. Archived categories are unavailable for new expenses, while existing expenses keep their category. On first run, you can pick suggested categories on `Oggi` or open `+ Aggiungi spesa` and create a category from the editor.
- Each category has a pastel colour and an icon from a 32-icon catalog. The editor suggests the least-used of the six palette colours and the user may pick another.
- **Per categoria** on **Oggi** lists active categories with a budget first, even when they have no spending. Each budgeted row shows spending, the limit, the amount left or exceeded, and a progress bar. Active categories without a budget appear when they have spending. Tap a row and select a tag to see its total, chart, and expenses for the month or year. Select **Tutti** to see the category budget.
- **Insight** shows the selected date range and total, then the first three category share rows. If there are more, **Mostra un’altra categoria** or **Mostra altre N categorie** reveals the remaining rows inline; no toggle appears for three or fewer. Each row keeps its share comparison, and the signed euro difference chart remains a separate view, ordered by largest absolute change first.
- Recap (`Il tuo novembre`, `Il tuo 2026`): Wrapped-style full-screen story cards for every closed month and year, computed on the device and opened from the month or year row of `Insight` (a year is reviewable from 30 December). Cards advance automatically. Hold to pause or tap to move. With a screen reader, use the previous and next buttons at your own pace. On the first local calendar day of a month, an eligible recap opens with a preview on the first app opening; choose `Apri il riepilogo` to read the story or `Chiudi` to dismiss it. The rest of that day is reserved for the recap. If one was available, the notification invitation can appear at the first normal app opening on a later local calendar day, only if notifications are not enabled, Android permission is not already granted and the choice is undecided. If no recap is available, the invitation can appear at the first normal app opening. Choose `Attiva notifiche` or `Non ora`; you can change this later with `Riepilogo del mese` in `Impostazioni`. Enabling requests Android notification permission when needed. If Android denies it, the preference stays on and Settings offers `Apri impostazioni Android` to grant permission. Notifications are scheduled for 09:00 local time on the first day of the month (1 January for the yearly recap); Android can delay delivery. The notification opens the recap and omits amounts.
- Every monthly or annual recap with spending includes a map. It shows where your spending went by type, category and tag, even if all expenses were of one type or in one category. Untagged expenses appear under `Senza tag`. The story pauses on the map. Tap the left half to go back or the right half to continue. Rotate to landscape to scroll through the full map. Select `Ingrandisci` to zoom in and scroll in both directions. Use `Condividi` to preview a PNG of the spending map card (`Storia`) or the full map (`Mappa completa`). Each preview starts with percentages only. Select `Con importi` to include amounts, then save the previewed image or share it through Android.
- Weekly, monthly or yearly recurring payments with optional end date. Due expenses are created when the app opens. A paused payment skips the occurrences missed while paused when it is resumed. When Android allows notifications, Centello schedules a reminder for 09:00 local time on the due date. Android can delay delivery.
- Voice, photo and PDF entry: create an expense draft from a spoken Italian phrase (`Inserimento vocale`), from a photo of a receipt or from a PDF using Firebase AI Logic after opt-in, with explicit confirmation in the expense editor.
- Home screen widgets: `Aggiungi` (add an expense by hand, by voice or from a photo, in four sizes), `Scorciatoie` (your four most used categories plus `Altra`), `Il mese` (total, remaining budget, comparison and category line), `Il ritmo` (the same with Oggi's daily chart), and `Budget per categoria` (current-month category budgets and spending). The monthly Oggi view omits its daily chart; `Il ritmo` retains it. Resize `Budget per categoria` to show more rows; extra height spaces the rows evenly, with tighter spacing for the first three rows, or tap it to open `Oggi`. A widget opens the app on the right screen, and the microphone and camera of `Aggiungi` open a panel over the launcher. Expense entry shortcuts also appear in the long-press menu of the app icon. Widgets follow the launcher's light and dark scheme and refresh after every saved change, a restored backup included.
- Settings are grouped as `Dati` (recurring payments, `Backup ed export`), `Notifiche` (`Riepilogo del mese`, with the delivery time or permission status and a link to Android settings when needed), `Voce, foto e PDF` and `Informazioni` (version, `Licenze`, `Informativa sulla privacy`).
- Backup and export (`Backup ed export`): create a backup file (`centello-yyyy-MM-dd.backup`) and export every expense to CSV (`;` separated, UTF-8 with BOM, for Excel or Sheets). Both are saved in the Download folder (on Android 9 and older the share sheet is used instead). `Ripristina backup` picks a backup file, compares what the file and the phone hold, and replaces the phone's data in one transaction after confirmation.
- Dark and light theme following the Android setting, with portrait and phone landscape layouts.
- Application data is stored locally in SQLite. Centello does not require an account and has no backend or sync. Android Auto Backup can copy the database to your Google account. You can also share a backup or CSV yourself. Optional voice, photo, and PDF entry sends the selected input and category context to Google through Firebase AI Logic after you enable it.

Android Auto Backup saves the database (and only the database) to your own Google account, so a new phone with the same account gets the expenses back. Consent and reminder preferences stay on the device. On a new phone, enable assisted drafts again if you want them. Centello rebuilds reminders at first launch. Storing receipt photos, localization, and configurable budget alerts are not part of the current version. The roadmap is tracked in [GitHub issues](https://github.com/christiancapoccetti/centello/issues).

## Home screen widgets

Widgets compute nothing: their words and numbers come from the same Application services as the Home (`HomeOverviewService`, `CategoryChoiceService`).

- **Opening the app:** a tap sends a typed `AppEntry` link in the intent data to `MainActivity`, and `AppEntryRouter` opens it once the Shell can navigate. An expense editor opened from a widget returns to the home screen when it is saved or closed.
- **Refresh:** `StoreChangeInterceptor` (EF Core) signals after every committed write and `HomeScreen` redraws every widget, coalescing signals. It also redraws at midnight, on time and time-zone changes and when the app window activates.
- **Look:** widget words are drawn in Archivo as tinted masks, and colours are `@color/theme_*` resources generated from `ThemeTokens`, so the scheme switches without the app running. See [DESIGN.md](DESIGN.md).

## Design

The visual system (colours, Archivo typography, components) is recorded in [DESIGN.md](DESIGN.md). The approved prototype of every screen is [docs/mockups/centello-prototype.html](docs/mockups/centello-prototype.html), and the owner's mark and Play Store icon are in `docs/brand/`.

## Architecture

The solution follows a pragmatic Clean Architecture approach with MVVM and the Result Pattern:

- `Centello.Domain`: entities, value objects, and domain rules.
- `Centello.Application`: use cases, repository contracts, and application services. `RecurringPaymentAutomation` runs behind an exclusive gate so a restore cannot overlap with creating due expenses. `Recap/` builds the recap decks (`RecapService`, one file per card under `Recap/Cards`, thresholds in `RecapRules`) and `RecapNoticeAutomation` decides the notification, behind ports.
- `Centello.Infrastructure`: EF Core and SQLite persistence. `SqliteDataBackup` is the only code besides EF that touches the database files (backup copy with `VACUUM INTO`, validation and migration on a private copy, replacement in one transaction); it signals the store change listener itself after a restore, since the copy bypasses EF. Editor view models share one window-lifetime `DbContext`, so `RepositoryBase` clears the change tracker after every save.
- `Centello.App`: .NET MAUI Android UI and view models. `Platforms/Android/Widgets` holds the widgets and `Platforms/Android/HomeScreen.cs` the one place that redraws them and publishes the launcher shortcuts; `Platforms/Android/Panel` holds the panel over the launcher, which hosts the voice and the photo capture; `RecapPage` plays the story and `AndroidRecapNoticeBoard` with `RecapNoticeReceiver` own the one alarm that posts the notice (re-armed on activation, boot, package update and time or zone change).
- `tests`: domain, application, and infrastructure test projects.

## Prerequisites

- .NET 10 SDK.
- .NET MAUI Android workload: `dotnet workload install maui-android`.
- Android SDK and a compatible JDK.
- An Android device with USB debugging enabled, or an Android emulator.

## Build and run on Android

Restore the solution and run the tests:

```powershell
dotnet restore Centello.slnx
dotnet test Centello.slnx --no-restore
```

If the Android SDK and JDK are already discoverable by the .NET workload, build and run the app on the connected device with:

```powershell
dotnet build src/Centello.App/Centello.App.csproj -t:Run -f net10.0-android
```

Otherwise, provide their locations explicitly:

```powershell
dotnet build src/Centello.App/Centello.App.csproj -t:Run -f net10.0-android `
  -p:AndroidSdkDirectory="<ANDROID_SDK_PATH>" `
  -p:JavaSdkDirectory="<JDK_PATH>"
```

Confirm that the target device is available with `adb devices` before running the app. The minimum supported Android API level is 24.

Debug builds use the development identity by default: the launcher shows `Centello Dev`, and Android installs it as `it.christiancapoccetti.centesimo.dev`. The long-press shortcuts, widgets and launcher panel use the same development identity. Development data stays on the Android device in the development app's private database and preferences, separate from the original Play app and its data.

To create a Release-configuration development APK, use `DevBuild=true`:

```powershell
dotnet publish src/Centello.App/Centello.App.csproj -c Release -f net10.0-android -p:DevBuild=true
```

The APK is written under `src/Centello.App/bin/Dev/Release/net10.0-android/publish/`. Install it with:

```powershell
adb install -r src/Centello.App/bin/Dev/Release/net10.0-android/publish/it.christiancapoccetti.centesimo.dev-Signed.apk
```

Development APKs use the workstation's Android debug key. The same key is sufficient to install updates, and Debug and Release development builds share the same app ID and device data. Google Play remains the original `it.christiancapoccetti.centesimo` app; build it using the Play instructions below.

## Build for Google Play

Google Play receives a signed Android App Bundle (AAB); Play App Signing re-signs the app delivered to users. The automated workflow expects an existing Play app and, for beta releases, an existing closed testing track. Complete any initial app or track setup manually if Play Console requires it. A normal Release build remains a locally debug-signed APK and cannot update a Play installation.

### One-time release setup

1. For an existing Play app, keep using its current upload key and closed testing track. Create a replacement key only if setting up a new app. The workflow targets the API track identifier `alpha` when `PLAY_CLOSED_TRACK` is explicitly set to `alpha`; configure this variable to the exact identifier of an existing closed track. Stable tags publish to production and do not use this variable.
2. In Google Cloud, enable the Android Publisher API (`androidpublisher.googleapis.com`) and IAM Service Account Credentials API (`iamcredentials.googleapis.com`) for the service account's project. The pinned `google-github-actions/auth` action generates an access token from the JSON key, so grant that service account `roles/iam.serviceAccountTokenCreator` on itself. Add it as a Play Console user with **Release apps to testing tracks** permission and access to this app. Separately grant **Release to production, exclude devices, and use Play App Signing** permission for production releases; testing permission does not include it.
3. Create the GitHub Actions environment before setting environment secrets. From the repository root, run `gh auth login`, then:

   ```powershell
   gh api --method PUT repos/{owner}/{repo}/environments/play-closed-beta
   ```

   Replace `{owner}/{repo}` with the repository slug. On a fresh repository this creates the environment used by the release workflow. In **Settings → Environments → play-closed-beta**, set **Deployment branches and tags** to **Selected branches and tags**, then allow only the `v*` tag pattern.
4. If this is a new app without an upload key, create one outside the repository and keep a secure backup of its file and password. For an existing app, use its existing upload key:

   ```powershell
   keytool -genkeypair -v -keystore "$HOME\keys\play-upload.jks" -alias upload -keyalg RSA -keysize 4096 -validity 10000
   ```

5. Add these two **environment secrets** to `play-closed-beta`: `PLAY_UPLOAD_KEYSTORE_BASE64` (the upload keystore encoded as one-line Base64) and `PLAY_UPLOAD_PASSWORD` (the keystore password). Stream the keystore to `gh`; set the password using its interactive masked prompt:

   ```powershell
   [Convert]::ToBase64String([IO.File]::ReadAllBytes("$HOME\keys\play-upload.jks")) | gh secret set PLAY_UPLOAD_KEYSTORE_BASE64 --env play-closed-beta
   gh secret set PLAY_UPLOAD_PASSWORD --env play-closed-beta
   ```

6. Add the service account's JSON key as environment secret `PLAY_SERVICE_ACCOUNT_JSON`, streamed from its downloaded file:

   ```powershell
   Get-Content -Raw .\play-service-account.json | gh secret set PLAY_SERVICE_ACCOUNT_JSON --env play-closed-beta
   ```

   Store that JSON file securely and remove the local copy when setup is complete.
7. Set these **environment variables**. Set `PLAY_VERSION_CODE_BASE` so its sum with the next GitHub Actions run number is greater than every version code already used on any Play track. For an existing app whose highest code is `2`, set the base to `2`; a first workflow run numbered `1` then publishes code `3`. Set `PLAY_CLOSED_TRACK` explicitly to `alpha` for the Alpha track:

   ```powershell
   gh variable set PLAY_VERSION_CODE_BASE --env play-closed-beta --body 2
   gh variable set PLAY_CLOSED_TRACK --env play-closed-beta --body alpha
   ```

8. Add `FIREBASE_ANDROID_PLAY_CONFIG_BASE64` as a secret in `play-closed-beta`. Use the one-line Base64 encoding of the Play project’s Android `google-services.json`. See the [Firebase operator checklist](docs/play-console.md#firebase-operator-checklist).
9. Set the `CENTELLO_INVITE_PUBLIC_KEY` Actions secret in `play-closed-beta` to the public key from the [invitation issuer](docs/play-console.md#issue-and-revoke-ai-invitations).
10. Protect release tags matching `v*` with a repository ruleset: restrict tag creation to trusted release maintainers, and prevent updates and deletion. Only a trusted publisher should create and publish releases for verified commits on `main`.

### Publish a Play release

Pull requests and pushes to `main` show test results in the logs and coverage in the run summary. CI on `main` provides separate **Rilascia in produzione** and **Rilascia in beta chiusa** links for its verified commit. Create and publish a GitHub Release from that commit using a tag matching `vMAJOR.MINOR.PATCH` or `vMAJOR.MINOR.PATCH-beta.N` (for example, `v1.2.0-beta.1`). Stable tags must have GitHub's prerelease checkbox clear; beta tags may be marked prerelease or published as ordinary releases. The tag must still point to the current `main` commit when signing, deploying, and retrying, and must have a successful push run of CI. Publish the release; drafts do not trigger deployment. The single workflow builds an upload-key-signed AAB, checks package identity and artifact integrity, and publishes stable `vX.Y.Z` releases as completed production releases (full rollout), while `vX.Y.Z-beta.N` releases go to `PLAY_CLOSED_TRACK`. Both use the Italian release notes from the GitHub release. Enter 1–500 Unicode characters in the release description; the workflow trims surrounding whitespace and rejects an empty or overlength description. Do not edit the release notes after signing; changed notes require a deliberate new release with a new tag.

The workflow retains its signed bundle for 3 days and reuses it on retries. If a run fails, rerun that same workflow run so it keeps the version code and bundle. A retry after Play accepted the release checks the existing bundle and completed track release, avoiding a duplicate upload. An active production rollout or draft production release blocks a new stable release until resolved. If Play has another change in review, the commit fails and the workflow stops; resolve the review before retrying either a beta or stable release. A paused Play release is not resumed by retry; handle it deliberately with a new release. Do not create a second release with the same tag to retry.

### Manual fallback

For an intentional manual upload, use the local upload key and Play Console. Raise `ApplicationVersion` before each upload. Keep the keystore and its password file outside the repository. Supply a file readable only by your user, containing the password on its first line. Set the two paths, then stage the Play Firebase configuration and build the signed bundle.

```powershell
$env:PLAY_UPLOAD_KEYSTORE = "$HOME\keys\play-upload.jks"
$env:PLAY_UPLOAD_PASSWORD_FILE = Read-Host "Path to the private upload password file"
$playConfig = Read-Host "Path to Play google-services.json"
$env:FIREBASE_ANDROID_PLAY_CONFIG_BASE64 = [Convert]::ToBase64String([IO.File]::ReadAllBytes($playConfig))
$env:CENTELLO_INVITE_PUBLIC_KEY = "<public key printed by the invitation issuer>"
$stage = Join-Path ([IO.Path]::GetTempPath()) ("centello-firebase-" + [guid]::NewGuid() + ".json")
try {
    node .github/scripts/stage-firebase-config.mjs play $stage
    if ($LASTEXITCODE -ne 0) { throw "Firebase configuration staging failed" }
    Remove-Item Env:FIREBASE_ANDROID_PLAY_CONFIG_BASE64
    dotnet build src/Centello.App/Centello.App.csproj -c Release -t:SignAndroidPackage -p:PlayRelease=true "-p:FirebaseAndroidConfigFile=$stage"
} finally {
    Remove-Item Env:FIREBASE_ANDROID_PLAY_CONFIG_BASE64 -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $stage -ErrorAction SilentlyContinue
}
```

The signed bundle is `src/Centello.App/bin/Release/net10.0-android/it.christiancapoccetti.centesimo-Signed.aab`; the `.aab` without `-Signed` is unsigned. Check the signer with `keytool -printcert -jarfile <bundle>` before uploading. Before a manual upload, test the Release build end to end on a phone, check Play's current target SDK and 16 KB memory page requirements, and re-check `THIRD_PARTY_NOTICES.md` against bundled packages after dependency or .NET SDK changes. The privacy policy is published at <https://christiancapoccetti.github.io/centello/privacy-policy.html>, and Play Console listing and policy answers are in [docs/play-console.md](docs/play-console.md).

## Assisted expense drafts

In **Impostazioni → Voce, foto e PDF**, turn on **Inserimento spese con l’AI**, review the disclosure and select **Acconsento**. Turn off the same switch to stop new assisted requests. If you update from a version that used OpenAI, enable assisted drafts again. Manual entry works offline and without Firebase configuration.

Each installation can generate five trial drafts across voice, photo, and PDF. A successful draft with usable fields counts even if you discard it in the editor. Failed or canceled requests and drafts with no usable fields leave the count unchanged.

To continue after the trial, use **Attiva un invito** in the same settings section. Share the installation ID with the issuer and enter the code you receive. If the app cannot verify your invite, you can enter the expense by hand. After revocation, you can use any remaining trial drafts.

- **Voice.** Tap the microphone on **Oggi** to start recording. The button shows a stop icon and the hint **In registrazione · Tocca per fermare**. Tap it again to prepare a draft for review, or wait for recording to stop automatically at 20 seconds. The launcher panel also stops at a second tap or after 20 seconds. Select **Annulla**, press Back, or leave the panel to cancel.
- **Photo or PDF.** On **Oggi**, tap the camera and select **Scatta una foto** (Android 13 and later), **Scegli dalla galleria**, or **Scegli un PDF**. Centello re-encodes photos as JPEG at up to 1,600 pixels on the longest side and strips photo metadata. PDFs are limited to 5 MiB and 1,000 pages. Centello also checks the encoded request size before sending.
- **Review.** Check the proposed amount, date, category and tag in the editor. Only **Salva spesa** creates a record, and saving requires a category.
- **Data sent.** Each request contains the recorded audio, the prepared photo or the full PDF, plus active category and tag names and today's date. Centello validates the structured result locally. See the [privacy policy](docs/privacy-policy.md).

### Configure live assisted drafts on a development device

Use the Firebase development project for `it.christiancapoccetti.centesimo.dev` and set up App Check's debug provider. CI uses synthetic configuration to exercise packaging. A local build without configuration still supports manual entry.

Encode the development project's Android `google-services.json` as one-line Base64 in `FIREBASE_ANDROID_DEV_CONFIG_BASE64`. Stage it to a new temporary path and pass the path as `-p:FirebaseAndroidConfigFile=<path>` to the Debug build or to the Release development build with `-p:DevBuild=true`.

```sh
(
    set -e
    config_dir="$(mktemp -d)"
    trap 'rm -f "$config_dir/firebase.json"; rmdir "$config_dir"' EXIT
    node .github/scripts/stage-firebase-config.mjs dev "$config_dir/firebase.json"
    unset FIREBASE_ANDROID_DEV_CONFIG_BASE64
    dotnet build src/Centello.App/Centello.App.csproj -t:Run -f net10.0-android "-p:FirebaseAndroidConfigFile=$config_dir/firebase.json"
)
unset FIREBASE_ANDROID_DEV_CONFIG_BASE64
```

Register only the development installation’s debug token and keep it private. Use synthetic inputs on development builds. See the [Firebase operator checklist](docs/play-console.md#firebase-operator-checklist).

## License

Copyright © 2026 Christian Capoccetti.

Centello is source-available under the [PolyForm Noncommercial License 1.0.0](LICENSE): you may read, use, change and share the code for noncommercial purposes only. Commercial use is not permitted.

The name "Centello" and the logo in `docs/brand/` are not licensed.

Versions published up to the commit that adopted this license remain available under the GNU General Public License v3.0.

Contributions are accepted only under the terms in [CONTRIBUTING.md](CONTRIBUTING.md).
