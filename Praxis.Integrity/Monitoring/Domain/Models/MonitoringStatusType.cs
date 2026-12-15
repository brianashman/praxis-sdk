namespace Praxis.Core.Integrity.Monitoring.Models
{
	/// <summary>Identifies a monitoring status notification.</summary>
	public enum MonitoringStatusType
	{
		/// <summary>Monitoring has started.</summary>
		Started,
		/// <summary>Monitoring has stopped.</summary>
		Stopped,
		/// <summary>A scan took longer than its configured interval.</summary>
		IntervalExceeded,
		/// <summary>The monitor encountered an error.</summary>
		Error,
	}
}
