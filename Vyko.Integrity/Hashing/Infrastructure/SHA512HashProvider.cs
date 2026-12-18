using Vyko.Core.Integrity.Hashing;
using Vyko.Core.Integrity.Identifiers;
using System.Security.Cryptography;

namespace Vyko.Infrastructure.Integrity.Hashing
{
	internal class SHA512HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.SHA512;

		public string ComputeHash(Stream stream)
		{
			return Convert.ToHexString(SHA512.HashData(stream));
		}
	}
}
