using CoreMonitoringStatus = Praxis.Core.Integrity.Monitoring.Models.MonitoringStatus;

namespace Praxis.Integrity;

/// <summary>Describes a monitoring status notification.</summary>
public sealed class IntegrityMonitoringStatus
{
	internal IntegrityMonitoringStatus(CoreMonitoringStatus status)
	{
		Type = status.Status.ToString();
		Message = status.Message;
		Timestamp = status.TimeStamp;
	}

	/// <summary>Gets the monitoring status.</summary>
	public string Type { get; }

	/// <summary>Gets a description of the status.</summary>
	public string Message { get; }

	/// <summary>Gets the time the status was reported.</summary>
	public DateTime Timestamp { get; }
}
