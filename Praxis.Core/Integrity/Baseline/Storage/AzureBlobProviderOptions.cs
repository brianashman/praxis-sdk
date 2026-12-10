using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Baseline.Storage
{
	public sealed record AzureBlobProviderOptions(string StorageAccountName, string ContainerName) : StorageProviderOptions;
}
