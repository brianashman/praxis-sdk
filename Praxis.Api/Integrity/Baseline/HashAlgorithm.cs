namespace Praxis;

public static partial class Integrity
{
	/// <summary>Identifies a hash algorithm supported for baseline creation.</summary>
	public enum HashAlgorithm
	{
		/// <summary>MD5 hashing.</summary>
		MD5,
		/// <summary>SHA-1 hashing.</summary>
		SHA1,
		/// <summary>SHA-256 hashing.</summary>
		SHA256,
		/// <summary>SHA-384 hashing.</summary>
		SHA384,
		/// <summary>SHA-512 hashing.</summary>
		SHA512
	}
}
