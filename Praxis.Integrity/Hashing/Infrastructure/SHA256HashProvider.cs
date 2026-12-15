using Praxis.Core.Integrity.Hashing;
using Praxis.Core.Integrity.Identifiers;
using System.Security.Cryptography;

namespace Praxis.Infrastructure.Integrity.Hashing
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
