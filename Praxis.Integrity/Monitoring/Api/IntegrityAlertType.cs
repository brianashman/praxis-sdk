namespace Praxis.Integrity;

/// <summary>Contains identifiers for changes detected while checking a baseline.</summary>
public static class IntegrityAlertType
{
	/// <summary>The file no longer exists.</summary>
	public const string Deleted = "Deleted";
	/// <summary>The file hash differs from the baseline.</summary>
	public const string HashChanged = "HashChanged";
	/// <summary>The file size differs from the baseline.</summary>
	public const string FileSizeChanged = "FileSizeChanged";
}
