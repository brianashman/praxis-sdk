namespace Praxis.Core.Integrity.Baseline.Storage
{
	public interface IBaselineStorageProviderFactory
	{
		IBaselineStorageProvider Create(string provider);
	}
}
