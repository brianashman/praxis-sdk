namespace Praxis.Integrity;

/// <summary>Provides baseline creation, loading, scanning, and monitoring operations.</summary>
public interface IIntegrityService
{
	/// <summary>Creates baseline entries for a file or directory using the selected hash algorithm.</summary>
	/// <param name="path">The file or directory path to process.</param>
	/// <param name="algorithm">The hash algorithm to use.</param>
	/// <param name="recursive">Whether to include files in subdirectories.</param>
	/// <param name="cancellationToken">A token used to cancel baseline entry generation.</param>
	/// <returns>The generated baseline entries.</returns>
	IEnumerable<BaselineEntry> CreateBaseline(
		string path,
		HashAlgorithm algorithm,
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
	Baseline LoadBaseline(string path, BaselineFormat format);

	/// <summary>Loads a baseline from the selected storage provider.</summary>
	/// <param name="path">The path or storage key of the baseline.</param>
	/// <param name="format">The format of the baseline file.</param>
	/// <param name="storage">The provider and its settings.</param>
	/// <returns>The loaded baseline.</returns>
	Baseline LoadBaseline(string path, BaselineFormat format, BaselineStorageOptions storage);

	/// <summary>Loads a baseline from Azure Blob Storage in the specified format.</summary>
	/// <param name="blobName">The name of the baseline blob.</param>
	/// <param name="storageAccountName">The Azure Storage account name.</param>
	/// <param name="containerName">The blob container name.</param>
	/// <param name="format">The format of the baseline file.</param>
	/// <returns>The loaded baseline.</returns>
	Baseline LoadAzureBaseline(
		string blobName,
		string storageAccountName,
		string containerName,
		BaselineFormat format);

	/// <summary>Checks a loaded baseline once and returns the detected alerts.</summary>
	/// <param name="baseline">The baseline to check.</param>
	/// <param name="mode">The monitoring mode to use for the check.</param>
	/// <param name="cancellationToken">A token used to cancel the scan.</param>
	/// <returns>The alerts detected during the scan.</returns>
	IEnumerable<IntegrityAlert> ScanBaseline(
		Baseline baseline,
		MonitoringMode mode,
		CancellationToken cancellationToken);

	/// <summary>Monitors a loaded baseline continuously and returns detected alerts.</summary>
	/// <param name="baseline">The baseline to monitor.</param>
	/// <param name="mode">The monitoring mode to use.</param>
	/// <param name="intervalSeconds">The polling interval; ignored by event-driven monitoring.</param>
	/// <param name="statusChanged">An optional callback invoked when monitoring status changes.</param>
	/// <param name="cancellationToken">A token used to stop monitoring.</param>
	/// <returns>The alerts detected while monitoring.</returns>
	IEnumerable<IntegrityAlert> MonitorBaseline(
		Baseline baseline,
		MonitoringMode mode,
		int? intervalSeconds,
		Action<IntegrityMonitoringStatus>? statusChanged,
		CancellationToken cancellationToken);
}
