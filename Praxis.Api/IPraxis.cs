using Praxis.Integrity;

namespace Praxis.Api;

/// <summary>Provides access to the Praxis modules registered in the service provider.</summary>
public interface IPraxis
{
	/// <summary>Gets the Integrity module.</summary>
	IIntegrityService Integrity { get; }
}
