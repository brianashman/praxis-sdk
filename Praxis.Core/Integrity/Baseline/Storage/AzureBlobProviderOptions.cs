namespace Praxis.Core.Integrity.Baseline.Storage
{
	/// <summary>Specifies the Azure Storage account and container for baseline storage.</summary>
	/// <param name="StorageAccountName">The Azure Storage account name.</param>
	/// <param name="ContainerName">The blob container name.</param>
	public sealed record AzureBlobProviderOptions(string StorageAccountName, string ContainerName) : StorageProviderOptions;
}
