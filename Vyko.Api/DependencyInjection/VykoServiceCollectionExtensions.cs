using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Vyko.Integrity;

namespace Vyko.Api.DependencyInjection;

/// <summary>Registers the Vyko facade and all available modules.</summary>
public static class VykoServiceCollectionExtensions
{
	/// <summary>Registers the Vyko facade and module services.</summary>
	/// <param name="services">The service collection to add Vyko services to.</param>
	/// <returns>The service collection for chaining registrations.</returns>
	public static IServiceCollection AddVyko(this IServiceCollection services)
	{
		ArgumentNullException.ThrowIfNull(services);
		services.AddVykoIntegrity();
		services.TryAddTransient<IVyko, VykoFacade>();
		return services;
	}
}
