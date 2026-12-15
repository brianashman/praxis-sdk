using Microsoft.Extensions.DependencyInjection.Extensions;
using Praxis.Api;
using Praxis.Integrity;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registers the Praxis facade and all available modules.</summary>
public static class PraxisServiceCollectionExtensions
{
	/// <summary>Registers the Praxis facade and module services.</summary>
	/// <param name="services">The service collection to add Praxis services to.</param>
	/// <returns>The service collection for chaining registrations.</returns>
	public static IServiceCollection AddPraxis(this IServiceCollection services)
	{
		ArgumentNullException.ThrowIfNull(services);
		services.AddPraxisIntegrity();
		services.TryAddTransient<IPraxis, PraxisFacade>();
		return services;
	}
}
