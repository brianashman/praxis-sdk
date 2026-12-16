using Microsoft.Extensions.DependencyInjection;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Identifiers;
using Praxis.Core.Integrity.Monitoring;
using Praxis.Core.Integrity.Monitoring.Models;
using Praxis.Integrity.Application.Baseline;
using Praxis.Integrity.Application.Loading;
using CoreBaselineContext = Praxis.Core.Integrity.Baseline.Models.BaselineContext;

namespace Praxis.Integrity;

internal sealed class IntegrityService : IIntegrityService
{
	private readonly CreateBaselineUseCase _createBaselineUseCase;
	private readonly LoadBaselineUseCase _loadBaselineUseCase;
	private readonly IServiceScopeFactory _scopeFactory;

	public IntegrityService(
		CreateBaselineUseCase createBaselineUseCase,
		LoadBaselineUseCase loadBaselineUseCase,
		IServiceScopeFactory scopeFactory)
	{
		_createBaselineUseCase = createBaselineUseCase;
		_loadBaselineUseCase = loadBaselineUseCase;
		_scopeFactory = scopeFactory;
	}

	/// <inheritdoc />
	public IEnumerable<BaselineEntry> CreateBaseline(
		string path,
		HashAlgorithm algorithm,
		bool recursive,
		CancellationToken cancellationToken)
	{
		foreach (var entry in _createBaselineUseCase.CreateEntries(path, algorithm, recursive, cancellationToken))
		{
			yield return new BaselineEntry(entry);
		}
	}

	/// <inheritdoc />
	public BaselineCreationResult CreateBaselineFile(BaselineCreationOptions options, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(options);
		var storage = options.Storage ?? new BaselineStorageOptions();
		return _createBaselineUseCase.Execute(options, storage.ProviderOptions, cancellationToken);
	}

	/// <inheritdoc />
	public Baseline LoadBaseline(string path, BaselineFormat format) =>
		LoadBaseline(path, format, new BaselineStorageOptions());

	/// <inheritdoc />
	public Baseline LoadBaseline(string path, BaselineFormat format, BaselineStorageOptions storage)
	{
		ArgumentNullException.ThrowIfNull(storage);
		return ToBaseline(
			_loadBaselineUseCase.Execute(path, storage.Provider, GetFormatIdentifier(format), storage.ProviderOptions),
			format);
	}

	/// <inheritdoc />
	public IEnumerable<IntegrityAlert> ScanBaseline(
		Baseline baseline,
		MonitoringMode mode,
		CancellationToken cancellationToken)
	{
		using var scope = _scopeFactory.CreateScope();
		var monitor = scope.ServiceProvider.GetRequiredService<IIntegrityMonitorFactory>().Create(GetMonitorIdentifier(mode));
		foreach (var alert in monitor.Scan(baseline.Context, cancellationToken))
		{
			yield return new IntegrityAlert(alert);
		}
	}

	/// <inheritdoc />
	public IEnumerable<IntegrityAlert> MonitorBaseline(
		Baseline baseline,
		MonitoringMode mode,
		int? intervalSeconds,
		Action<IntegrityMonitoringStatus>? statusChanged,
		CancellationToken cancellationToken)
	{
		using var scope = _scopeFactory.CreateScope();
		var monitor = scope.ServiceProvider.GetRequiredService<IIntegrityMonitorFactory>().Create(GetMonitorIdentifier(mode));
		EventHandler<MonitoringStatus>? statusHandler = statusChanged is null
			? null
			: (_, status) => statusChanged(new IntegrityMonitoringStatus(status));

		if (statusHandler is not null)
		{
			monitor.StatusChanged += statusHandler;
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
			if (statusHandler is not null)
			{
				monitor.StatusChanged -= statusHandler;
			}
		}
	}

	private static Baseline ToBaseline(CoreBaselineContext context, BaselineFormat format) => new(context, format);

	private static string GetAlgorithmIdentifier(HashAlgorithm algorithm) => algorithm switch
	{
		HashAlgorithm.MD5 => AlgorithmType.MD5,
		HashAlgorithm.SHA1 => AlgorithmType.SHA1,
		HashAlgorithm.SHA256 => AlgorithmType.SHA256,
		HashAlgorithm.SHA384 => AlgorithmType.SHA384,
		HashAlgorithm.SHA512 => AlgorithmType.SHA512,
		_ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, null)
	};

	private static string GetFormatIdentifier(BaselineFormat format) => format switch
	{
		BaselineFormat.Json => OutputFormat.Json,
		BaselineFormat.Xml => OutputFormat.XML,
		_ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
	};

	private static string GetMonitorIdentifier(MonitoringMode mode) => mode switch
	{
		MonitoringMode.EventDriven => MonitoringEngineProvider.Event,
		MonitoringMode.Polling => MonitoringEngineProvider.Polling,
		_ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null)
	};
}
