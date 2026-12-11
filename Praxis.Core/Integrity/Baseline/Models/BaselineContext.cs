namespace Praxis.Core.Integrity.Baseline.Models
{
	/// <summary>Associates a loaded baseline document with its source path.</summary>
	/// <param name="Path">The path or storage key used to load the baseline.</param>
	/// <param name="BaselineDocument">The loaded baseline document.</param>
	public record BaselineContext(string Path, BaselineDocument BaselineDocument);
}
