namespace Praxis.Core.Integrity.Hashing
{
	public interface IHashProvider
	{
		string Algorithm { get; }
		string ComputeHash(Stream stream);
	}
}
