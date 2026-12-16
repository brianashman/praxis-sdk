namespace Praxis.Integrity;

/// <summary>Describes the outcome of creating a baseline file.</summary>
/// <param name="IsSuccess">Whether the baseline file was created.</param>
/// <param name="Message">A message describing the outcome.</param>
/// <param name="FilesSaved">The number of entries written to the baseline.</param>
/// <param name="OutputPath">The destination path or storage key.</param>
/// <param name="Duration">The time taken to create and save the baseline.</param>
/// <param name="BaselineFileSize">The size of the serialized baseline in bytes.</param>
public sealed record BaselineCreationResult(
	bool IsSuccess,
	string Message,
	int FilesSaved,
	string OutputPath,
	TimeSpan Duration,
	long BaselineFileSize);
