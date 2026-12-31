# Mauimazing.AppUpdate

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.AppUpdate)](https://www.nuget.org/packages/Com.Mauimazing.AppUpdate)
[![CI](https://github.com/mauimazing/Mauimazing.AppUpdate/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.AppUpdate/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.AppUpdate/blob/main/LICENSE)

In-app updates for .NET MAUI on Android. `IAppUpdater` asks Google Play whether it has a newer version of your app, and runs the update without the user leaving the app for the Play Store.
Learn more at [mauimazing.com/docs/plugins/app-update](https://mauimazing.com/docs/plugins/app-update).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.AppUpdate/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **Check for an update.** `CheckForUpdateAsync` asks Google Play and returns the build of the update, for how many days it has been available, and the priority that you gave the release.
- **Immediate update.** `StartUpdateAsync` hands over to Google Play, which covers the app, installs the new version and restarts the app.
- **Flexible update.** `DownloadUpdateAsync` downloads the update while the user keeps using the app and reports the progress. `InstallUpdateAsync` installs it at a moment that your app chooses.
- **Resume an update.** The check reports an update that isn't finished or not installed. `StartUpdateAsync` resumes an immediate update, and `DownloadUpdateAsync` joins a running download.
- **A declined update is a cancellation.** A user who declines gives an `OperationCanceledException`, like every other canceled operation in your app.
- **Errors with a cause.** A build that didn't come from Google Play gives an `AppUpdateException` that says so, and so does a Play Store that doesn't answer.
- **No UI and no policy.** Your app writes the update message and decides whether an old version may still run.
- **No code in your activity.** The package brings its own manifest entry, so the Android project of your app needs no changes.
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

Updates work on Android devices with the Play Store. On iOS, Mac Catalyst and Windows the package builds, and `IAppUpdater.IsSupported` is `false`.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.AppUpdate/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that asks Google Play for an update of itself, starts or downloads it and shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.AppUpdate/blob/main/samples/README.md) explains how to run it on each platform.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/app-update/installation), the package and the registration
- [Check for updates](https://mauimazing.com/docs/plugins/app-update/check-for-updates), when to ask and what Google Play answers
- [Install an immediate update](https://mauimazing.com/docs/plugins/app-update/install-an-immediate-update), the start, the restart and an update that the user left halfway
- [Install a flexible update](https://mauimazing.com/docs/plugins/app-update/install-a-flexible-update), the download with its progress, the installation and an update that is still waiting
- [Test updates](https://mauimazing.com/docs/plugins/app-update/test-updates), internal app sharing and what a test build needs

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

Inject `IAppUpdater` and ask Google Play once at each app start:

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
                || (update.IsImmediateAllowed && (update.Priority >= 4 || update.DaysAvailable >= 7));
        }
        catch (AppUpdateException)
        {
            // The build didn't come from Google Play, or the Play Store doesn't answer.
            return false;
        }
    }
}
```

The snippet offers an update that the user left halfway, an urgent one, and any other after a week. The limits of 4 and 7 are examples. The plugin shows nothing to the user, so the message is up to your app.

### Start an immediate update

`StartUpdateAsync` asks Google Play again by itself and starts the update:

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
    // exception.Error tells you why Google Play couldn't run the update.
}
```

Google Play restarts the app on the new version, so the call usually doesn't return. Save the state of your app before it. When the user leaves the update halfway, the check reports `AppUpdateStatus.InProgress`, and the same call resumes it.

### Download and install a flexible update

`DownloadUpdateAsync` completes when the update is downloaded, and `InstallUpdateAsync` installs it:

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
    // The user declined the update or canceled its download.
}
catch (AppUpdateException exception)
{
    // exception.Error tells you why Google Play couldn't download or install the update.
}
```

`DownloadProgress` and `AskToRestartAsync` stand for your own page. Google Play restarts the app during the installation, so save its state before. A downloaded update also waits for the next app start: the check then reports `AppUpdateStatus.Downloaded`, and your app calls `InstallUpdateAsync` alone.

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
