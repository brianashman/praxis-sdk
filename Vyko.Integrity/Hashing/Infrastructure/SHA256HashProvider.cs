using Vyko.Core.Integrity.Hashing;
using Vyko.Core.Integrity.Identifiers;
using System.Security.Cryptography;

namespace Vyko.Infrastructure.Integrity.Hashing
{
	internal class SHA256HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.SHA256;

		public string ComputeHash(Stream stream)
		{
			return Convert.ToHexString(SHA256.HashData(stream));
		}
	}
}
