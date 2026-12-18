using Vyko.Integrity;

namespace Vyko.Api;

/// <summary>Provides access to the Vyko modules registered in the service provider.</summary>
public interface IVyko
{
	/// <summary>Gets the Integrity module.</summary>
	IIntegrityService Integrity { get; }
}
