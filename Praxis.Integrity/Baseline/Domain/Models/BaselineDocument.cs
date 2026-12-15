namespace Praxis.Core.Integrity.Baseline.Models
{
	/// <summary>Contains baseline metadata and the entries captured for the baseline.</summary>
	/// <param name="Metadata">Describes the source and creation settings.</param>
	/// <param name="Results">The baseline entries.</param>
	public record BaselineDocument(BaselineMetadata Metadata, IReadOnlyCollection<BaselineEntry> Results);
}
