namespace Praxis.Core.Integrity.Identifiers
{
	/// <summary>Contains hash algorithm identifiers supported by the integrity providers.</summary>
	public static class AlgorithmType
	{
		/// <summary>Identifies SHA-256.</summary>
		public const string SHA256 = "sha256";
		/// <summary>Identifies SHA-512.</summary>
		public const string SHA512 = "sha512";
		/// <summary>Identifies SHA-384.</summary>
		public const string SHA384 = "sha384";
		/// <summary>Identifies SHA-1.</summary>
		public const string SHA1 = "sha1";
		/// <summary>Identifies MD5.</summary>
		public const string MD5 = "md5";
	}
}
