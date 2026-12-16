using Microsoft.Extensions.DependencyInjection;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Baseline.Storage;
using Praxis.Core.Integrity.Identifiers;
using Praxis.Core.Integrity.Monitoring;
using Praxis.Core.Integrity.Monitoring.Models;
using Praxis.Infrastructure.Integrity.Baseline.Loading;
using Praxis.Integrity.Application.Baseline;
using CoreBaselineContext = Praxis.Core.Integrity.Baseline.Models.BaselineContext;

namespace Praxis.Integrity;

internal sealed class IntegrityService : IIntegrityService
{
	private readonly CreateBaselineUseCase _createBaselineUseCase;
	private readonly BaselineLoader _baselineLoader;
	private readonly IServiceScopeFactory _scopeFactory;

	public IntegrityService(
		CreateBaselineUseCase createBaselineUseCase,
		BaselineLoader baselineLoader,
		IServiceScopeFactory scopeFactory)
	{
		_createBaselineUseCase = createBaselineUseCase;
		_baselineLoader = baselineLoader;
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
		return _createBaselineUseCase.Execute(options, GetStorageProviderOptions(storage), cancellationToken);
	}

	/// <inheritdoc />
	public Baseline LoadBaseline(string path, BaselineFormat format) =>
		LoadBaseline(path, format, new BaselineStorageOptions());

	/// <inheritdoc />
	public Baseline LoadBaseline(string path, BaselineFormat format, BaselineStorageOptions storage)
	{
		ArgumentNullException.ThrowIfNull(storage);
		var providerOptions = GetStorageProviderOptions(storage);
		return ToBaseline(
			_baselineLoader.LoadBaseline(path, storage.Provider, GetFormatIdentifier(format), providerOptions),
			format);
	}

	/// <inheritdoc />
	public Baseline LoadAzureBaseline(
		string blobName,
		string storageAccountName,
		string containerName,
		BaselineFormat format) =>
		LoadBaseline(
			blobName,
			format,
			new BaselineStorageOptions(StorageProvider.Azure, storageAccountName, containerName));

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

	private static StorageProviderOptions? GetStorageProviderOptions(BaselineStorageOptions storage)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(storage.Provider);

		if (string.Equals(storage.Provider, StorageProvider.Azure, StringComparison.OrdinalIgnoreCase))
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(storage.AzureStorageAccountName);
			ArgumentException.ThrowIfNullOrWhiteSpace(storage.AzureContainerName);
			return new AzureBlobProviderOptions(storage.AzureStorageAccountName, storage.AzureContainerName);
		}

		if (storage.AzureStorageAccountName is not null || storage.AzureContainerName is not null)
		{
			throw new ArgumentException("Azure settings can only be used with the Azure storage provider.", nameof(storage));
		}

		return null;
	}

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
