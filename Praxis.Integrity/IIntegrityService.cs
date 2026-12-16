namespace Praxis.Integrity;

/// <summary>Provides baseline creation, loading, scanning, and monitoring operations.</summary>
public interface IIntegrityService
{
	/// <summary>Creates baseline entries for a file or directory using the selected hash algorithm identifier.</summary>
	/// <param name="path">The file or directory path to process.</param>
	/// <param name="algorithm">The registered hash algorithm identifier.</param>
	/// <param name="recursive">Whether to include files in subdirectories.</param>
	/// <param name="cancellationToken">A token used to cancel baseline entry generation.</param>
	/// <returns>The generated baseline entries.</returns>
	IEnumerable<BaselineEntry> CreateBaseline(
		string path,
		string algorithm,
		bool recursive,
		CancellationToken cancellationToken);

	/// <summary>Creates and saves a baseline file to the requested output path.</summary>
	/// <param name="options">The baseline input, output, algorithm, and format settings.</param>
	/// <param name="cancellationToken">A token used to cancel baseline creation.</param>
	/// <returns>The result of creating the baseline file.</returns>
	BaselineCreationResult CreateBaselineFile(BaselineCreationOptions options, CancellationToken cancellationToken);

	/// <summary>Loads a baseline from local file storage.</summary>
	/// <param name="path">The path of the baseline file.</param>
	/// <param name="format">The format of the baseline file.</param>
	/// <returns>The loaded baseline.</returns>
	Baseline LoadBaseline(string path, string format);

	/// <summary>Loads a baseline from the selected storage provider.</summary>
	/// <param name="path">The path or storage key of the baseline.</param>
	/// <param name="format">The registered baseline format identifier.</param>
	/// <param name="storage">The provider and its settings.</param>
	/// <returns>The loaded baseline.</returns>
	Baseline LoadBaseline(string path, string format, BaselineStorageOptions storage);

	/// <summary>Loads and checks a baseline once, returning detected alerts.</summary>
	/// <param name="baselinePath">The path or storage key of the baseline file.</param>
	/// <param name="engine">The registered monitoring engine identifier.</param>
	/// <param name="storage">The provider and its settings; defaults to local storage.</param>
	/// <param name="cancellationToken">A token used to cancel the scan.</param>
	/// <returns>The alerts detected during the scan.</returns>
	IEnumerable<IntegrityAlert> ScanBaseline(
		string baselinePath,
		string engine,
		BaselineStorageOptions? storage = null,
		CancellationToken cancellationToken = default);

	/// <summary>Loads and monitors a baseline continuously, returning detected alerts and status events.</summary>
	/// <param name="baselinePath">The path or storage key of the baseline file.</param>
	/// <param name="engine">The registered monitoring engine identifier.</param>
	/// <param name="intervalSeconds">The polling interval; ignored by event-driven monitoring.</param>
	/// <param name="eventListener">An optional callback invoked when monitoring status events occur.</param>
	/// <param name="storage">The provider and its settings; defaults to local storage.</param>
	/// <param name="cancellationToken">A token used to stop monitoring.</param>
	/// <returns>The alerts detected while monitoring.</returns>
	IEnumerable<IntegrityAlert> MonitorBaseline(
		string baselinePath,
		string engine,
		int? intervalSeconds = null,
		Action<IntegrityMonitoringStatus>? eventListener = null,
		BaselineStorageOptions? storage = null,
		CancellationToken cancellationToken = default);
}
