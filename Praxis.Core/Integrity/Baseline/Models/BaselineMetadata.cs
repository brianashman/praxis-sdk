namespace Praxis.Core.Integrity.Baseline.Models
{
	/// <summary>Describes the format, source path, and scope of a baseline.</summary>
	/// <param name="OutputFormat">The baseline format identifier.</param>
	/// <param name="RootPath">The root file or directory path.</param>
	/// <param name="CreatedAt">The time the baseline was created.</param>
	/// <param name="IsRecursive">Whether subdirectories were included.</param>
	public record BaselineMetadata(string OutputFormat, string RootPath, DateTime CreatedAt, bool IsRecursive);
}
