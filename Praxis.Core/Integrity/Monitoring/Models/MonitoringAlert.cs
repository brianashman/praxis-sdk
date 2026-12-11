namespace Praxis.Core.Integrity.Monitoring.Models
{
	/// <summary>Describes a change detected while checking a baseline.</summary>
	/// <param name="Path">The path of the affected file.</param>
	/// <param name="AlertType">The kind of change detected.</param>
	/// <param name="AlertMessage">A message describing the change.</param>
	/// <param name="Timestamp">The time the alert was created.</param>
	/// <param name="LastModified">The file's last-modified time, when available.</param>
	/// <param name="PreviousValue">The baseline value, when available.</param>
	/// <param name="CurrentValue">The current file value, when available.</param>
	public record MonitoringAlert(
		string Path, AlertType AlertType,
		string AlertMessage, DateTime Timestamp, DateTime? LastModified,
		string? PreviousValue, string? CurrentValue);
}
