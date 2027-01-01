# Mauimazing.AppUpdate

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.AppUpdate)](https://www.nuget.org/packages/Com.Mauimazing.AppUpdate)
[![CI](https://github.com/mauimazing/Mauimazing.AppUpdate/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.AppUpdate/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.AppUpdate/blob/main/LICENSE)

App updates for .NET MAUI on Android, iOS, Mac Catalyst and Windows. `IAppUpdater` asks Google Play, the App Store or the Microsoft Store whether it has a newer version of your app. Google Play and the Microsoft Store then run the update from inside the app, and on iOS and Mac Catalyst the plugin opens the page of your app in the App Store.
Learn more at [mauimazing.com/docs/plugins/app-update](https://mauimazing.com/docs/plugins/app-update).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.AppUpdate/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **Check for an update.** `CheckForUpdateAsync` asks the store and returns whether it has an update. Google Play also tells the age, the build and the priority that you gave the release, the App Store tells the age and the version, and the Microsoft Store tells whether you marked the update as mandatory.
- **Start an update.** `StartUpdateAsync` hands over to the store. On Android, Google Play runs an immediate update: it covers the app, installs the new version and restarts the app. On iOS and Mac Catalyst, the page of your app opens in the App Store, where the user taps Update. On Windows, the Microsoft Store downloads and installs the update.
- **The right App Store entry.** The check searches the country of the user's App Store, compares the Mac version on Mac Catalyst, and leaves out a version that needs a newer operating system than the device has.
- **Flexible update on Android and Windows.** `DownloadUpdateAsync` downloads the update while the user keeps using the app and reports the progress. `InstallUpdateAsync` installs it at a moment that your app chooses.
- **Resume an update on Android.** The check reports an update that isn't finished or not installed. `StartUpdateAsync` resumes an immediate update, and `DownloadUpdateAsync` joins a running download.
- **A declined update is a cancellation.** A user who declines gives an `OperationCanceledException`, like every other canceled operation in your app.
- **Errors with a cause.** An app that the store doesn't know gives an `AppUpdateException` that says so, and so does a store that doesn't answer.
- **No UI and no policy.** Your app writes the update message and decides whether an old version may still run.
- **No code in your activity or window.** The plugin finds the window that the dialogs of Windows belong to. The package brings its own manifest entry, so the Android project of your app needs no changes.
- **Support detection.** `IsSupported` tells you whether an update can arrive on this device.
- **One API for every platform.** Shared code uses `IAppUpdater` and needs no `#if` blocks.
- **Dependency injection or static access.** Register with `UseMauimazingAppUpdate()` and inject `IAppUpdater`, or use `AppUpdater.Default`.
- **One dependency on Android.** Besides .NET MAUI, the package depends only on Microsoft's binding for Google's In-App Updates library, which is under the [Play Core Software Development Kit Terms of Service](https://developer.android.com/guide/playcore/license). The package itself is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

Updates work on Android devices with the Play Store, on iOS, on Mac Catalyst, and on Windows in an app that runs as an MSIX package. In an unpackaged Windows app, `IAppUpdater.IsSupported` is `false`. The flexible update works on Android and Windows. On iOS and Mac Catalyst its two methods give a `FeatureNotSupportedException`.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.AppUpdate/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that asks the store for an update of itself, starts or downloads it and shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.AppUpdate/blob/main/samples/README.md) explains how to run it on each platform.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/app-update/installation), the package and the registration
- [Check for updates](https://mauimazing.com/docs/plugins/app-update/check-for-updates), when to ask and what each store answers
- [Install an immediate update](https://mauimazing.com/docs/plugins/app-update/install-an-immediate-update), the start on each platform, the restart and an update that the user left halfway
- [Install a flexible update](https://mauimazing.com/docs/plugins/app-update/install-a-flexible-update), the download with its progress on Android and Windows, the installation and an update that is still waiting
- [Test updates](https://mauimazing.com/docs/plugins/app-update/test-updates), internal app sharing at Google, a test build with the bundle ID of your app at Apple, and the published app that Microsoft requires

## Installation

```shell
dotnet add package Com.Mauimazing.AppUpdate
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.AppUpdate;

builder
    .UseMauiApp<App>()
    .UseMauimazingAppUpdate();
```

## Usage

### Check for an update

Inject `IAppUpdater` and ask the store once at each app start:

```csharp
public class UpdateViewModel(IAppUpdater appUpdater)
{
    public async Task<bool> ShouldOfferUpdateAsync()
    {
        if (!appUpdater.IsSupported)
        {
            return false;
        }

        try
        {
            AppUpdateInfo update = await appUpdater.CheckForUpdateAsync();

            return update.Status == AppUpdateStatus.InProgress
                || (update.IsImmediateAllowed && (update.Priority >= 4 || update.DaysAvailable is null or >= 7));
        }
        catch (AppUpdateException)
        {
            // The store doesn't know the app or doesn't answer.
            return false;
        }
    }
}
```

The snippet offers an update that the user left halfway, an urgent one, and any other after a week. When the store doesn't tell the age, as on Windows, it offers the update at once. The limits of 4 and 7 are examples. The plugin shows nothing to the user, so the message is up to your app.

### Start an update

`StartUpdateAsync` asks the store again by itself and hands over to it:

```csharp
try
{
    await appUpdater.StartUpdateAsync();
}
catch (OperationCanceledException)
{
    // The user declined the update.
}
catch (AppUpdateException exception)
{
    // exception.Error tells you why the store couldn't run the update.
}
```

On Android, Google Play restarts the app on the new version, so the call usually doesn't return. Save the state of your app before it. When the user leaves the update halfway, the check reports `AppUpdateStatus.InProgress`, and the same call resumes it.

On iOS and Mac Catalyst, the call completes when the App Store has opened. The user still has to tap Update there.

On Windows, the Microsoft Store downloads and installs the update. Windows asks the user before each of the two steps, and the installation usually closes the app.

### Download and install a flexible update

On Android and Windows, `DownloadUpdateAsync` completes when the update is downloaded, and `InstallUpdateAsync` installs it. The App Store has no flexible update, so offer it only while `AppUpdateInfo.IsFlexibleAllowed` is `true`:

```csharp
try
{
    await appUpdater.DownloadUpdateAsync(new Progress<double>(share => DownloadProgress = share));

    if (await AskToRestartAsync())
    {
        await appUpdater.InstallUpdateAsync();
    }
}
catch (OperationCanceledException)
{
    // The user declined the update, its download or its installation.
}
catch (AppUpdateException exception)
{
    // exception.Error tells you why the store couldn't download or install the update.
}
```

`DownloadProgress` and `AskToRestartAsync` stand for your own page. Google Play restarts the app during the installation, and Windows usually closes it, so save its state before.

On Android, a downloaded update also waits for the next app start: the check then reports `AppUpdateStatus.Downloaded`, and your app calls `InstallUpdateAsync` alone. On Windows, call `DownloadUpdateAsync` again after an app start, before `InstallUpdateAsync`.

### Use it without dependency injection

`AppUpdater.Default` is the same instance that dependency injection resolves:

```csharp
var isSupported = AppUpdater.Default.IsSupported;
```

## Documentation

See [mauimazing.com/docs/plugins/app-update](https://mauimazing.com/docs/plugins/app-update) for the members, types and errors, and for how to test an update.

## Development

You need the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`) and, for iOS and Mac Catalyst, the Xcode version that the workload requires. The Windows target only builds on Windows.

```shell
dotnet build Mauimazing.AppUpdate.slnx
dotnet test --project tests/Mauimazing.AppUpdate.Tests
```

Platform code is split by filename suffix: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` for iOS and Mac Catalyst, `*.windows.cs`, and `*.net.cs` for the plain `net10.0` target that the unit tests run.

Pull requests are squash-merged, so the title follows [Conventional Commits](https://www.conventionalcommits.org): `feat:` and `fix:` cause a release, `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't. [release-please](https://github.com/googleapis/release-please) keeps a release pull request with the next version and the changelog, and merging it publishes the package to NuGet. The versions follow [Semantic Versioning](https://semver.org) and are listed on the [releases page](https://github.com/mauimazing/Mauimazing.AppUpdate/releases).

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.AppUpdate/issues).

## License

See [LICENSE](https://github.com/mauimazing/Mauimazing.AppUpdate/blob/main/LICENSE).
