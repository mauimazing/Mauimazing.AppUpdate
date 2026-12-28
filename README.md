# Mauimazing.AppUpdate

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.AppUpdate)](https://www.nuget.org/packages/Com.Mauimazing.AppUpdate)
[![CI](https://github.com/mauimazing/Mauimazing.AppUpdate/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.AppUpdate/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.AppUpdate/blob/main/LICENSE)

App updates for .NET MAUI. `IAppUpdater` is one API for the app store of each platform: Google Play on Android, the App Store on iOS and Mac Catalyst, and the Microsoft Store on Windows.
Learn more at [mauimazing.com/docs/plugins/app-update](https://mauimazing.com/docs/plugins/app-update).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.AppUpdate/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **One API for every platform.** Shared code uses `IAppUpdater` and needs no `#if` blocks.
- **Support detection.** `IsSupported` tells you whether the platform has an app store that the plugin can ask for updates.
- **Dependency injection or static access.** Register with `UseMauimazingAppUpdate()` and inject `IAppUpdater`, or use `AppUpdater.Default`.
- **No third-party dependencies.** The package depends only on .NET MAUI and is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

`IAppUpdater.IsSupported` is `true` on all four platforms.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.AppUpdate/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.AppUpdate/blob/main/samples/README.md) explains how to run it on each platform.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/app-update/installation), the package and the registration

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

### Check for support

Inject `IAppUpdater` and read `IsSupported` before you show anything that has to do with updates:

```csharp
public class SettingsViewModel(IAppUpdater appUpdater)
{
    public bool ShowUpdateSection => appUpdater.IsSupported;
}
```

### Use it without dependency injection

`AppUpdater.Default` is the same instance that dependency injection resolves:

```csharp
var isSupported = AppUpdater.Default.IsSupported;
```

## Documentation

See [mauimazing.com/docs/plugins/app-update](https://mauimazing.com/docs/plugins/app-update) for the members and types, and for the store that each platform uses.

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
