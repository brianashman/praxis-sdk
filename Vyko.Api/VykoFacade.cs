using Vyko.Integrity;

namespace Vyko.Api;

internal sealed class VykoFacade(IIntegrityService integrity) : IVyko
{
	public IIntegrityService Integrity { get; } = integrity;
}
