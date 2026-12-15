using Praxis.Core.Integrity.Hashing;
using Praxis.Core.Integrity.Identifiers;
using System.Security.Cryptography;

namespace Praxis.Infrastructure.Integrity.Hashing
{
	internal class MD5HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.MD5;

		public string ComputeHash(Stream stream) =>
			Convert.ToHexString(MD5.HashData(stream));

	}
}
