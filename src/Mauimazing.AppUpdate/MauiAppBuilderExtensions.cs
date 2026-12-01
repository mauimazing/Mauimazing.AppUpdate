using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mauimazing.AppUpdate;

/// <summary>
/// Extension methods for registering Mauimazing.AppUpdate with a <see cref="MauiAppBuilder"/>.
/// </summary>
public static class MauiAppBuilderExtensions
{
	/// <summary>
	/// Registers <see cref="IAppUpdater"/> as a singleton that resolves to <see cref="AppUpdater.Default"/>.
	/// </summary>
	/// <param name="builder">The <see cref="MauiAppBuilder"/> to configure.</param>
	/// <returns>The same <paramref name="builder"/> instance, so calls can be chained.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
	public static MauiAppBuilder UseMauimazingAppUpdate(this MauiAppBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		builder.Services.TryAddSingleton(static _ => AppUpdater.Default);

		return builder;
	}
}
