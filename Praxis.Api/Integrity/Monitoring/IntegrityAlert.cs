using CoreMonitoringAlert = Praxis.Core.Integrity.Monitoring.Models.MonitoringAlert;

namespace Praxis;

public static partial class Integrity
{
	/// <summary>Describes a change detected while checking a baseline.</summary>
	public sealed class IntegrityAlert
	{
		internal IntegrityAlert(CoreMonitoringAlert alert)
		{
			Path = alert.Path;
			Type = (IntegrityAlertType)alert.AlertType;
			Message = alert.AlertMessage;
			Timestamp = alert.Timestamp;
			LastModified = alert.LastModified;
			PreviousValue = alert.PreviousValue;
			CurrentValue = alert.CurrentValue;
		}

		/// <summary>Gets the path of the affected file.</summary>
		public string Path { get; }

		/// <summary>Gets the type of change detected.</summary>
		public IntegrityAlertType Type { get; }

		/// <summary>Gets a description of the change.</summary>
		public string Message { get; }

		/// <summary>Gets the time the alert was created.</summary>
		public DateTime Timestamp { get; }

		/// <summary>Gets the file's last-modified time, when available.</summary>
		public DateTime? LastModified { get; }

		/// <summary>Gets the baseline value, when available.</summary>
		public string? PreviousValue { get; }

		/// <summary>Gets the current file value, when available.</summary>
		public string? CurrentValue { get; }
	}
}
