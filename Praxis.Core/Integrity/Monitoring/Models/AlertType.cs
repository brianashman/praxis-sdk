namespace Praxis.Core.Integrity.Monitoring.Models
{
	/// <summary>Identifies a change detected by an integrity monitor.</summary>
	public enum AlertType
	{
		/// <summary>The file no longer exists.</summary>
		Deleted,
		/// <summary>The file hash differs from the baseline.</summary>
		HashChanged,
		/// <summary>The file size differs from the baseline.</summary>
		FileSizeChanged,
	}
}
