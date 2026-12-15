using Praxis.Core.Integrity.Baseline.Storage;

namespace Praxis.Infrastructure.Integrity.Baseline.Storage
{
	internal class BaselineStorageProviderFactory : IBaselineStorageProviderFactory
	{
		private readonly IEnumerable<IBaselineStorageProvider> _providers;
		public BaselineStorageProviderFactory(IEnumerable<IBaselineStorageProvider> providers)
		{
			_providers = providers;
		}

		public IBaselineStorageProvider Create(string provider)
		{
			var providerInstance = _providers.FirstOrDefault(p => p.Identifier.Equals(provider, StringComparison.OrdinalIgnoreCase));

			return providerInstance ?? throw new ArgumentException($"No storage provider found for identifier '{provider}'", nameof(provider));
		}
	}
}
