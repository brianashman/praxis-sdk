using Vyko.Core.Integrity.Hashing;
using Vyko.Core.Integrity.Identifiers;
using System.Security.Cryptography;

namespace Vyko.Infrastructure.Integrity.Hashing
{
	internal class SHA384HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.SHA384;

		public string ComputeHash(Stream stream) =>
			Convert.ToHexString(SHA384.HashData(stream));
	}
}
