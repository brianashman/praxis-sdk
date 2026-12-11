using CoreBaselineMetadata = Praxis.Core.Integrity.Baseline.Models.BaselineMetadata;

namespace Praxis;

public static partial class Integrity
{
	/// <summary>Describes the source and scope of a baseline.</summary>
	public sealed class IntegrityBaselineMetadata
	{
		internal IntegrityBaselineMetadata(CoreBaselineMetadata metadata, BaselineFormat format)
		{
			Format = format;
			RootPath = metadata.RootPath;
			CreatedAt = metadata.CreatedAt;
			IsRecursive = metadata.IsRecursive;
		}

		/// <summary>Gets the baseline document format.</summary>
		public BaselineFormat Format { get; }

		/// <summary>Gets the root file or directory path.</summary>
		public string RootPath { get; }

		/// <summary>Gets the time the baseline was created.</summary>
		public DateTime CreatedAt { get; }

		/// <summary>Gets a value indicating whether subdirectories were included.</summary>
		public bool IsRecursive { get; }
	}
}
