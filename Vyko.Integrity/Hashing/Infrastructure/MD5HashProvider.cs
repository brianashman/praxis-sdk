using Vyko.Core.Integrity.Hashing;
using Vyko.Core.Integrity.Identifiers;
using System.Security.Cryptography;

namespace Vyko.Infrastructure.Integrity.Hashing
{
	internal class MD5HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.MD5;

		public string ComputeHash(Stream stream) =>
			Convert.ToHexString(MD5.HashData(stream));

	}
}
