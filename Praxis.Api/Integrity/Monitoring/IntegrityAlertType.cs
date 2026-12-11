namespace Praxis.Integrity;

/// <summary>Identifies a change detected while checking a baseline.</summary>
public enum IntegrityAlertType
{
	/// <summary>The file no longer exists.</summary>
	Deleted,
	/// <summary>The file hash differs from the baseline.</summary>
	HashChanged,
	/// <summary>The file size differs from the baseline.</summary>
	FileSizeChanged
}
