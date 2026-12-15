namespace Praxis.Core.Integrity.Monitoring.Models
{
	/// <summary>Describes a monitoring status notification.</summary>
	/// <param name="Status">The status reported by the monitor.</param>
	/// <param name="Message">A description of the status.</param>
	/// <param name="TimeStamp">The time the status was reported.</param>
	public record MonitoringStatus(MonitoringStatusType Status, string Message, DateTime TimeStamp);
}
