using Praxis.Core.Integrity.Hashing;
using Praxis.Core.Integrity.Identifiers;
using System.Security.Cryptography;

namespace Praxis.Infrastructure.Integrity.Hashing
{
	internal class SHA384HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.SHA384;

		public string ComputeHash(Stream stream) =>
			Convert.ToHexString(SHA384.HashData(stream));
	}
}
