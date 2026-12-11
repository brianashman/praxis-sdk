using Microsoft.Extensions.Logging.Abstractions;
using Praxis.Core.Integrity.Monitoring;
using CoreMonitoringStatus = Praxis.Core.Integrity.Monitoring.Models.MonitoringStatus;
using Praxis.Infrastructure.Integrity.Monitoring.Baseline;

namespace Praxis;

public static partial class Integrity
{
	/// <summary>Checks a loaded baseline once and returns the detected alerts.</summary>
	/// <param name="baseline">The baseline to check.</param>
	/// <param name="mode">The monitoring mode to use for the check.</param>
	/// <param name="cancellationToken">A token used to cancel the scan.</param>
	/// <returns>The alerts detected during the scan.</returns>
	public static IEnumerable<IntegrityAlert> ScanBaseline(
		Baseline baseline,
		MonitoringMode mode,
		CancellationToken cancellationToken) =>
		ScanBaselineEntries(baseline, mode, cancellationToken);

	/// <summary>Monitors a loaded baseline continuously and returns detected alerts.</summary>
	/// <param name="baseline">The baseline to monitor.</param>
	/// <param name="mode">The monitoring mode to use.</param>
	/// <param name="intervalSeconds">The polling interval; ignored by event-driven monitoring.</param>
	/// <param name="statusChanged">An optional callback invoked when monitoring status changes.</param>
	/// <param name="cancellationToken">A token used to stop monitoring.</param>
	/// <returns>The alerts detected while monitoring.</returns>
	public static IEnumerable<IntegrityAlert> MonitorBaseline(
		Baseline baseline,
		MonitoringMode mode,
		int? intervalSeconds,
		Action<IntegrityMonitoringStatus>? statusChanged,
		CancellationToken cancellationToken) =>
		MonitorBaselineEntries(baseline, mode, intervalSeconds, statusChanged, cancellationToken);

	private static IEnumerable<IntegrityAlert> ScanBaselineEntries(
		Baseline baseline,
		MonitoringMode mode,
		CancellationToken cancellationToken)
	{
		var monitor = CreateMonitor(mode);
		foreach (var alert in monitor.Scan(baseline.Context, cancellationToken))
		{
			yield return new IntegrityAlert(alert);
		}
	}

	private static IEnumerable<IntegrityAlert> MonitorBaselineEntries(
		Baseline baseline,
		MonitoringMode mode,
		int? intervalSeconds,
		Action<IntegrityMonitoringStatus>? statusChanged,
		CancellationToken cancellationToken)
	{
		var monitor = CreateMonitor(mode);
		EventHandler<CoreMonitoringStatus>? handler = statusChanged is null
			? null
			: (_, status) => statusChanged(new IntegrityMonitoringStatus(status));

		if (handler is not null)
		{
			monitor.StatusChanged += handler;
		}

		try
		{
			foreach (var alert in monitor.Monitor(baseline.Context, intervalSeconds, cancellationToken))
			{
				yield return new IntegrityAlert(alert);
			}
		}
		finally
		{
			if (handler is not null)
			{
				monitor.StatusChanged -= handler;
			}
		}
	}

	private static IIntegrityMonitor CreateMonitor(MonitoringMode mode) => mode switch
	{
		MonitoringMode.EventDriven => new EventBaselineFileMonitor(
			NullLogger<EventBaselineFileMonitor>.Instance,
			CreateHashProviderFactory()),
		MonitoringMode.Polling => new PollingBaselineFileMonitor(
			NullLogger<PollingBaselineFileMonitor>.Instance,
			CreateHashProviderFactory()),
		_ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null)
	};
}
