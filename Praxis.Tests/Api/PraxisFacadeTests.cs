using Microsoft.Extensions.DependencyInjection;
using Praxis.Api;

namespace Praxis.Tests.Api;

public class PraxisFacadeTests
{
	[Fact]
	public void AddPraxis_ResolvesFacadeWithIntegrityModule()
	{
		var services = new ServiceCollection();
		services.AddPraxis();

		using var provider = services.BuildServiceProvider();
		var praxis = provider.GetRequiredService<IPraxis>();

		Assert.NotNull(praxis.Integrity);
	}
}
