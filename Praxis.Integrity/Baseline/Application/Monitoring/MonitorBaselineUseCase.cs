using Praxis.Core.Integrity.Baseline.Storage;
using Praxis.Core.Integrity.Monitoring;
using Praxis.Core.Integrity.Monitoring.Models;
using Praxis.Infrastructure.Integrity.Baseline.Loading;

namespace Praxis.Integrity.Application.Monitoring;

internal sealed class MonitorBaselineUseCase(
	BaselineLoader baselineLoader,
	IIntegrityMonitorFactory integrityMonitorFactory)
{
	public event EventHandler<MonitoringStatus>? StatusChanged;

	public IEnumerable<MonitoringAlert> CheckBaseline(
		string baselinePath,
		string storageProvider,
		string engine,
		StorageProviderOptions? options,
		CancellationToken cancellationToken)
	{
		var format = Path.GetExtension(baselinePath).TrimStart('.').ToLowerInvariant();
		var baselineContext = baselineLoader.LoadBaseline(baselinePath, storageProvider, format, options);
		var monitor = integrityMonitorFactory.Create(engine);
		monitor.StatusChanged += ForwardStatusChanged;
		return monitor.Scan(baselineContext, cancellationToken);
	}

	public IEnumerable<MonitoringAlert> MonitorBaseline(
		string baselinePath,
		string storageProvider,
		string engine,
		StorageProviderOptions? options,
		int? intervalSeconds,
		CancellationToken cancellationToken)
	{
		var format = Path.GetExtension(baselinePath).TrimStart('.').ToLowerInvariant();
		var baselineContext = baselineLoader.LoadBaseline(baselinePath, storageProvider, format, options);
		var monitor = integrityMonitorFactory.Create(engine);
		monitor.StatusChanged += ForwardStatusChanged;
		return monitor.Monitor(baselineContext, intervalSeconds, cancellationToken);
	}

	private void ForwardStatusChanged(object? sender, MonitoringStatus status) =>
		StatusChanged?.Invoke(sender, status);
}
