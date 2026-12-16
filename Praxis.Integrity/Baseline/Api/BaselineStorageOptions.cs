using Praxis.Core.Integrity.Baseline.Storage;

namespace Praxis.Integrity;

/// <summary>Specifies the baseline storage provider and its settings.</summary>
/// <param name="Provider">The registered storage provider identifier; defaults to local storage.</param>
/// <param name="ProviderOptions">Options consumed by the selected storage provider.</param>
public sealed record BaselineStorageOptions(
	string Provider = "local",
	StorageProviderOptions? ProviderOptions = null);
