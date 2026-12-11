using CoreBaselineContext = Praxis.Core.Integrity.Baseline.Models.BaselineContext;

namespace Praxis;

public static partial class Integrity
{
	/// <summary>Represents a loaded integrity baseline.</summary>
	public sealed class Baseline
	{
		internal CoreBaselineContext Context { get; }

		internal Baseline(CoreBaselineContext context, BaselineFormat format)
		{
			Context = context;
			SourcePath = context.Path;
			Metadata = new IntegrityBaselineMetadata(context.BaselineDocument.Metadata, format);
			Entries = Array.AsReadOnly(context.BaselineDocument.Results.Select(entry => new BaselineEntry(entry)).ToArray());
		}

		/// <summary>Gets the path or storage key from which the baseline was loaded.</summary>
		public string SourcePath { get; }

		/// <summary>Gets the baseline metadata.</summary>
		public IntegrityBaselineMetadata Metadata { get; }

		/// <summary>Gets the files recorded in the baseline.</summary>
		public IReadOnlyList<BaselineEntry> Entries { get; }
	}
}
