namespace Praxis.Core.Integrity.Baseline.Models
{
	public record CreateBaselineResults(bool IsSuccess, string Message, int FilesSaved, string OutputPath, TimeSpan Duration, long BaselineFileSize);
}
