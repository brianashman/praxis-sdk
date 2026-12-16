using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Baseline.Storage;
using Praxis.Infrastructure.Integrity.Baseline.Loading;

namespace Praxis.Integrity.Application.Loading;

internal sealed class LoadBaselineUseCase(BaselineLoader baselineLoader)
{
	public BaselineContext Execute(
		string path,
		string storageProvider,
		string format,
		StorageProviderOptions? options) =>
		baselineLoader.LoadBaseline(path, storageProvider, format, options);
}
