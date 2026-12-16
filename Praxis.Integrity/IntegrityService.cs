using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Integrity.Application.Baseline;
using Praxis.Integrity.Application.Loading;
using Praxis.Integrity.Application.Monitoring;
using CoreBaselineContext = Praxis.Core.Integrity.Baseline.Models.BaselineContext;

namespace Praxis.Integrity;

internal sealed class IntegrityService : IIntegrityService
{
	private readonly CreateBaselineUseCase _createBaselineUseCase;
	private readonly LoadBaselineUseCase _loadBaselineUseCase;
	private readonly MonitorBaselineUseCase _monitorBaselineUseCase;
	public IntegrityService(
		CreateBaselineUseCase createBaselineUseCase,
		LoadBaselineUseCase loadBaselineUseCase,
		MonitorBaselineUseCase monitorBaselineUseCase)
	{
		_createBaselineUseCase = createBaselineUseCase;
		_loadBaselineUseCase = loadBaselineUseCase;
		_monitorBaselineUseCase = monitorBaselineUseCase;
	}

	/// <inheritdoc />
	public IEnumerable<BaselineEntry> CreateBaseline(
		string path,
		string algorithm,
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
	public Baseline LoadBaseline(string path, string format) =>
		LoadBaseline(path, format, new BaselineStorageOptions());

	/// <inheritdoc />
	public Baseline LoadBaseline(string path, string format, BaselineStorageOptions storage)
	{
		ArgumentNullException.ThrowIfNull(storage);
		return ToBaseline(
			_loadBaselineUseCase.Execute(path, storage.Provider, format, storage.ProviderOptions),
			format);
	}

	/// <inheritdoc />
	public IEnumerable<IntegrityAlert> ScanBaseline(
		string baselinePath,
		string engine,
		BaselineStorageOptions? storage = null,
		CancellationToken cancellationToken = default)
	{
		foreach (var alert in _monitorBaselineUseCase.CheckBaseline(
			baselinePath,
			engine,
			storage ?? new BaselineStorageOptions(),
			cancellationToken))
		{
			yield return new IntegrityAlert(alert);
		}
	}

	/// <inheritdoc />
	public IEnumerable<IntegrityAlert> MonitorBaseline(
		string baselinePath,
		string engine,
		int? intervalSeconds = null,
		Action<IntegrityMonitoringStatus>? eventListener = null,
		BaselineStorageOptions? storage = null,
		CancellationToken cancellationToken = default)
	{
		foreach (var alert in _monitorBaselineUseCase.MonitorBaseline(
			baselinePath,
			engine,
			intervalSeconds,
			eventListener is null ? null : status => eventListener(new IntegrityMonitoringStatus(status)),
			storage ?? new BaselineStorageOptions(),
			cancellationToken))
		{
			yield return new IntegrityAlert(alert);
		}
	}

	private static Baseline ToBaseline(CoreBaselineContext context, string format) => new(context, format);
}
