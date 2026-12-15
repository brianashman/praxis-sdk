using Praxis.Core.Integrity.Hashing;
using Praxis.Core.Integrity.Identifiers;
using System.Security.Cryptography;

namespace Praxis.Infrastructure.Integrity.Hashing
{
	internal class SHA1HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.SHA1;


		public string ComputeHash(Stream stream) =>
			Convert.ToHexString(SHA1.HashData(stream));
	}
}
