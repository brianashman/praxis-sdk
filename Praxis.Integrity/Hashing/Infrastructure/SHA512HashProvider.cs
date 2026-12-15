using Praxis.Core.Integrity.Hashing;
using Praxis.Core.Integrity.Identifiers;
using System.Security.Cryptography;

namespace Praxis.Infrastructure.Integrity.Hashing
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
