using CoreBaselineEntry = Praxis.Core.Integrity.Baseline.BaselineEntry;

namespace Praxis;

public static partial class Integrity
{
	/// <summary>Describes a file and its baseline hash.</summary>
	public sealed class BaselineEntry
	{
		internal BaselineEntry(CoreBaselineEntry entry)
		{
			FileName = entry.FileName;
			Path = entry.Path;
			Hash = entry.Hash;
			Algorithm = entry.Algorithm;
			FileSize = entry.FileSize;
			CreatedAt = entry.CreatedAt;
		}

		/// <summary>Gets the file name.</summary>
		public string FileName { get; }

		/// <summary>Gets the file path.</summary>
		public string Path { get; }

		/// <summary>Gets the file hash.</summary>
		public string Hash { get; }

		/// <summary>Gets the identifier of the algorithm used to calculate the hash.</summary>
		public string Algorithm { get; }

		/// <summary>Gets the file size in bytes.</summary>
		public long FileSize { get; }

		/// <summary>Gets the time the baseline entry was created.</summary>
		public DateTime CreatedAt { get; }
	}
}
