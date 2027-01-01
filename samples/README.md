# Mauimazing.AppUpdate sample app

A small .NET MAUI app for Android, iOS, Mac Catalyst and Windows that asks the store for an update of itself with Mauimazing.AppUpdate, starts or downloads the update and shows what the plugin detects on your device. Use it to try the plugin before you add it to your own app, or to test changes to the library. It references the library source, so every change under `src/` shows up the next time you run it.

## What it shows

- **Update support:** whether an update can arrive on this device (`IAppUpdater.IsSupported`). The value is `true` on Android when the Play Store is installed and turned on, always `true` on iOS and Mac Catalyst, and `false` on Windows, because the sample runs there without a package.
- **Check for an update:** a button that asks Google Play, the App Store or the Microsoft Store (`IAppUpdater.CheckForUpdateAsync`), and every member of the `AppUpdateInfo` that comes back. An error is shown as it is, with its `AppUpdateError` and its message.
- **Immediate update:** a button that starts the update or resumes one that isn't finished (`IAppUpdater.StartUpdateAsync`). It is on while the last check allows an immediate update. On iOS and Mac Catalyst it opens the page of the app in the App Store, and on Windows the Microsoft Store downloads and installs the update. The page also shows how the call ended: completed, canceled or with an error.
- **Flexible update:** a button that downloads the update or joins its download (`IAppUpdater.DownloadUpdateAsync`), a progress bar, and a button that installs the downloaded update (`IAppUpdater.InstallUpdateAsync`). The download button follows the last check. The install button is on after a download, and after a check that reports a downloaded update. Both stay off on iOS and Mac Catalyst, because the App Store has no flexible update.
- **API:** the calls the app makes and what they return on this device: the injected `IAppUpdater`, the static `AppUpdater.Default`, and a check that both return the same instance.
- **Device:** platform, OS version, model, idiom and whether it runs on a physical device or an emulator/simulator.

The ID of the sample is in no store, so the check ends with the error `AppNotFound`. On Windows the check is off, because no update can arrive. [See an update of your own app](#see-an-update-of-your-own-app) explains how to get a real answer.

The interesting code is in two files:

| File | What it does |
| ---- | ------------ |
| [`MauiProgram.cs`](Mauimazing.AppUpdate.Sample/MauiProgram.cs) | Registers the plugin with `UseMauimazingAppUpdate()` |
| [`MainViewModel.cs`](Mauimazing.AppUpdate.Sample/MainViewModel.cs) | Gets `IAppUpdater` injected, checks for an update, starts it, downloads and installs it, and handles the results |

## Requirements

- The .NET SDK pinned in [`global.json`](../global.json) and the MAUI workload: `dotnet workload install maui`
- **Android:** the Android SDK, plus an emulator or a phone with USB debugging enabled. Without the Play Store on the device, `IsSupported` is `false`.
- **iOS and Mac Catalyst:** a Mac with the Xcode version your MAUI workload requires
- **Windows:** Windows 10 version 1809 or later

## Run it

Run these commands from the repository root. You can also open `Mauimazing.AppUpdate.slnx` in Visual Studio, Rider or VS Code, pick `Mauimazing.AppUpdate.Sample` as the startup project, and choose a device.

### Android

Start an emulator or connect a phone, then run:

```shell
dotnet build samples/Mauimazing.AppUpdate.Sample -t:Run -f net10.0-android
```

If more than one device is connected, choose one with `adb devices` and add `-p:AdbTarget=-s%20<serial>`.

### iOS Simulator

```shell
dotnet build samples/Mauimazing.AppUpdate.Sample -t:Run -f net10.0-ios
```

The app opens in the default simulator. To pick a different one, find its UDID with `xcrun simctl list devices` and add `-p:_DeviceName=:v2:udid=<UDID>`.

### Mac

```shell
dotnet build samples/Mauimazing.AppUpdate.Sample -t:Run -f net10.0-maccatalyst
```

### Windows

The sample runs unpackaged on Windows, so it needs no MSIX package or signing certificate:

```shell
dotnet run --project samples/Mauimazing.AppUpdate.Sample -f net10.0-windows10.0.19041.0
```

Without a package, `IsSupported` is `false` and every button is off. [Microsoft Store](#microsoft-store) explains what a real answer needs.

## See an update of your own app

### Google Play

Google Play answers for an app that it knows: the same application ID, the same signing key, and a Google Account on the device that has installed the app from Google Play. Build the sample with the ID and the key of an app of yours, and with a version code lower than the one in Google Play. Without a newer version there, the check still ends with `AppNotFound`, because the Play Store didn't install the sample.

```shell
dotnet publish samples/Mauimazing.AppUpdate.Sample -c Release -f net10.0-android \
  -p:ApplicationId=com.example.yourapp \
  -p:ApplicationVersion=1 \
  -p:AndroidPackageFormat=apk \
  -p:AndroidKeyStore=true \
  -p:AndroidSigningKeyStore=/absolute/path/to/your.keystore \
  -p:AndroidSigningKeyAlias=<alias> \
  -p:AndroidSigningStorePass=env:KEYSTORE_PASSWORD \
  -p:AndroidSigningKeyPass=env:KEY_PASSWORD
```

Set the environment variables `KEYSTORE_PASSWORD` and `KEY_PASSWORD` first. Uninstall your own app from the device, because the sample takes its place, and then install the signed APK from `samples/Mauimazing.AppUpdate.Sample/bin/Release/net10.0-android/publish` with `adb install`.

This works only if you have the key that signs the app on the device. With Play App Signing, that can be a key that Google holds. In that case use internal app sharing: build the sample twice with your ID and two version codes, upload both, install the lower one through its link, and open the link of the higher one without installing it. [Test updates](https://mauimazing.com/docs/plugins/app-update/test-updates) has the steps.

An update replaces the sample with the version from Google Play.

### App Store

The App Store answers for every build with the bundle ID of an app that is in the App Store. A signing key isn't needed for that. Build the sample with the bundle ID of your app and a version lower than the one in the App Store:

```shell
dotnet build samples/Mauimazing.AppUpdate.Sample -t:Run -f net10.0-ios \
  -p:ApplicationId=com.example.yourapp \
  -p:ApplicationDisplayVersion=1.0
```

For the Mac, use `-f net10.0-maccatalyst`. Your app needs an entry in the Mac App Store for that, because the check compares the Mac version there.

- **Country:** the check searches the country that StoreKit reports. For a debug build that can be the US, whatever your region is. An app that isn't available there gives the error `AppNotFound`, and the message names the country.
- **Delay:** Apple's lookup service caches its answers, so a new release can take a day to show up.
- **Simulator:** the check works in the iOS Simulator. The start button gives the error `StoreUnavailable` there, because the simulator has no App Store app.

On an iPhone, you also need the signing identity of the team that owns the bundle ID, and the sample takes the place of your own app.

### Microsoft Store

Microsoft requires an app that is published in the Microsoft Store, so the sample as it is can't show an update. Publish your own app with the plugin, install it from the Microsoft Store and submit a package with a higher version. [Test updates](https://mauimazing.com/docs/plugins/app-update/test-updates) has the steps.

## Troubleshooting

- **Android: `XA0137` (`run-as` failed) or "Activity class does not exist".** Unlock the emulator or phone and run again. Android doesn't create app data or start new apps until the device has been unlocked once after boot.
- **iOS or Mac Catalyst: "This version of .NET for iOS requires Xcode …".** Your Xcode doesn't match the installed workload. Install the Xcode version from the message, or update the workload with `dotnet workload update`.

## Using the plugin in your own app

The sample uses a project reference so it always builds against the latest library source. In your own app, install the NuGet package instead:

```shell
dotnet add package Com.Mauimazing.AppUpdate
```

Then follow [Installation](../README.md#installation) and [Usage](../README.md#usage) in the main README.
