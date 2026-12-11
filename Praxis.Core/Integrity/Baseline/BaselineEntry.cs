namespace Praxis.Core.Integrity.Baseline
{
	/// <summary>Describes a file and its baseline hash.</summary>
	public class BaselineEntry
	{
		/// <summary>Gets or sets the file name.</summary>
		public required string FileName { get; set; }
		/// <summary>Gets or sets the file path.</summary>
		public required string Path { get; set; }
		/// <summary>Gets or sets the file hash.</summary>
		public required string Hash { get; set; }
		/// <summary>Gets or sets the hash algorithm identifier.</summary>
		public required string Algorithm { get; set; }
		/// <summary>Gets or sets the file size in bytes.</summary>
		public long FileSize { get; set; }
		/// <summary>Gets the time the baseline entry was created.</summary>
		public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
		//for reference later
		//DateOnly.FromDateTime(DateTime.Now);
	}
}
