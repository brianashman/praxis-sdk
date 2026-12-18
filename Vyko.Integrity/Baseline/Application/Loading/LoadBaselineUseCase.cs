using Vyko.Core.Integrity.Baseline.Models;
using Vyko.Core.Integrity.Baseline.Storage;
using Vyko.Infrastructure.Integrity.Baseline.Loading;

namespace Vyko.Integrity.Application.Loading;

internal sealed class LoadBaselineUseCase(BaselineLoader baselineLoader)
{
	public BaselineContext Execute(
		string path,
		string storageProvider,
		string format,
		StorageProviderOptions? options) =>
		baselineLoader.LoadBaseline(path, storageProvider, format, options);
}
