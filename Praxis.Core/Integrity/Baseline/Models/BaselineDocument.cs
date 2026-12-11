namespace Praxis.Core.Integrity.Baseline.Models
{
	public record BaselineDocument(BaselineMetadata Metadata, IReadOnlyCollection<BaselineEntry> Results);
}
