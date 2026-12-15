using Praxis.Integrity;

namespace Praxis.Api;

internal sealed class PraxisFacade(IIntegrityService integrity) : IPraxis
{
	public IIntegrityService Integrity { get; } = integrity;
}
