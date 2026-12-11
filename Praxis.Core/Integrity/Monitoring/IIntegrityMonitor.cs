using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Monitoring.Models;

namespace Praxis.Core.Integrity.Monitoring
{
	// TODO:
	// Add monitoring exporter factory.
	// Exporters selected by self-identifying format name.
	// Monitor optionally exports alerts as they are generated.
	/// <summary>Checks files against a baseline once or continuously.</summary>
	public interface IIntegrityMonitor
	{
		/// <summary>Gets the monitoring engine identifier.</summary>
		public string Engine { get; }
		/// <summary>Occurs when the monitor reports a status change.</summary>
		event EventHandler<MonitoringStatus> StatusChanged;
		/// <summary>Checks the baseline once and returns detected alerts.</summary>
		/// <param name="baselineContext">The baseline to check.</param>
		/// <param name="cancellationToken">A token used to cancel the scan.</param>
		/// <returns>The alerts detected during the scan.</returns>
		IEnumerable<MonitoringAlert> Scan(BaselineContext baselineContext, CancellationToken cancellationToken);
		/// <summary>Monitors the baseline continuously and returns detected alerts.</summary>
		/// <param name="baselineContext">The baseline to monitor.</param>
		/// <param name="intervalSeconds">The polling interval when supported by the selected engine.</param>
		/// <param name="cancellationToken">A token used to stop monitoring.</param>
		/// <returns>The alerts detected while monitoring.</returns>
		IEnumerable<MonitoringAlert> Monitor(BaselineContext baselineContext, int? intervalSeconds, CancellationToken cancellationToken);
	}
}
