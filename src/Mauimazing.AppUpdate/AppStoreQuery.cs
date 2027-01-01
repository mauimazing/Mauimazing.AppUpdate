namespace Mauimazing.AppUpdate;

internal sealed record AppStoreQuery(string BundleId, string InstalledVersion, string OSVersion, string? Country, bool IsMac);
