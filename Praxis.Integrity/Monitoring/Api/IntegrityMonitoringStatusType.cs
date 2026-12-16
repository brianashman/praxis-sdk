namespace Praxis.Integrity;

/// <summary>Contains identifiers for monitoring status notifications.</summary>
public static class IntegrityMonitoringStatusType
{
	/// <summary>Monitoring has started.</summary>
	public const string Started = "Started";
	/// <summary>Monitoring has stopped.</summary>
	public const string Stopped = "Stopped";
	/// <summary>A scan took longer than its configured interval.</summary>
	public const string IntervalExceeded = "IntervalExceeded";
	/// <summary>The monitor encountered an error.</summary>
	public const string Error = "Error";
}
