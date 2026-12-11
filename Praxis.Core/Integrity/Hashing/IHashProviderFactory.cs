namespace Praxis.Core.Integrity.Hashing
{
	public interface IHashProviderFactory
	{
		IHashProvider Create(string algorithm);
	}
}
