using Microsoft.Extensions.DependencyInjection;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Monitoring;
using Praxis.Core.Integrity.Monitoring.Models;
using Praxis.Infrastructure.Integrity.Baseline.Loading;
using Praxis.Integrity.Application.Loading;
using Praxis.Integrity;

namespace Praxis.Integrity.Application.Monitoring;

internal sealed class MonitorBaselineUseCase(
	LoadBaselineUseCase loadBaselineUseCase,
	IServiceScopeFactory scopeFactory)
{
	public IEnumerable<MonitoringAlert> CheckBaseline(
		string baselinePath,
		string engine,
		BaselineStorageOptions storage,
		CancellationToken cancellationToken)
	{
		var baselineContext = LoadBaseline(baselinePath, storage);
		using var scope = scopeFactory.CreateScope();
		var monitor = scope.ServiceProvider.GetRequiredService<IIntegrityMonitorFactory>().Create(engine);
		foreach (var alert in monitor.Scan(baselineContext, cancellationToken))
		{
			yield return alert;
		}
	}

	public IEnumerable<MonitoringAlert> MonitorBaseline(
		string baselinePath,
		string engine,
		int? intervalSeconds,
		Action<MonitoringStatus>? statusChanged,
		BaselineStorageOptions storage,
		CancellationToken cancellationToken)
	{
		var baselineContext = LoadBaseline(baselinePath, storage);
		using var scope = scopeFactory.CreateScope();
		var monitor = scope.ServiceProvider.GetRequiredService<IIntegrityMonitorFactory>().Create(engine);
		EventHandler<MonitoringStatus>? statusHandler = statusChanged is null
			? null
			: (_, status) => statusChanged(status);

		if (statusHandler is not null)
		{
			monitor.StatusChanged += statusHandler;
		}

		try
		{
			foreach (var alert in monitor.Monitor(baselineContext, intervalSeconds, cancellationToken))
			{
				yield return alert;
			}
		}
		finally
		{
			if (statusHandler is not null)
			{
				monitor.StatusChanged -= statusHandler;
			}
		}
	}

	private BaselineContext LoadBaseline(string path, BaselineStorageOptions storage)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(path);
		ArgumentException.ThrowIfNullOrWhiteSpace(storage.Provider);
		var format = Path.GetExtension(path).TrimStart('.');
		ArgumentException.ThrowIfNullOrWhiteSpace(format);
		return loadBaselineUseCase.Execute(path, storage.Provider, format, storage.ProviderOptions);
	}
}
