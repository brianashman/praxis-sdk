using Microsoft.Extensions.DependencyInjection;
using Vyko.Api;
using Vyko.Api.DependencyInjection;

namespace Vyko.Tests.Api;

public class VykoFacadeTests
{
	[Fact]
	public void AddVyko_ResolvesFacadeWithIntegrityModule()
	{
		var services = new ServiceCollection();
		services.AddVyko();

		using var provider = services.BuildServiceProvider();
		var vyko = provider.GetRequiredService<IVyko>();

		Assert.NotNull(vyko.Integrity);
	}
}
