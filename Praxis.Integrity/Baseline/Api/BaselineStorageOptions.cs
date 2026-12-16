namespace Praxis.Integrity;

/// <summary>Specifies the baseline storage provider and its settings.</summary>
/// <param name="Provider">The registered storage provider identifier; defaults to local storage.</param>
/// <param name="AzureStorageAccountName">The Azure Storage account name when using Azure.</param>
/// <param name="AzureContainerName">The Azure container name when using Azure.</param>
public sealed record BaselineStorageOptions(
	string Provider = "local",
	string? AzureStorageAccountName = null,
	string? AzureContainerName = null);
