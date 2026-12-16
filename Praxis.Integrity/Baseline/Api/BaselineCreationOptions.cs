namespace Praxis.Integrity;

/// <summary>Options for creating and saving a baseline file.</summary>
/// <param name="InputPath">The file or directory to include in the baseline.</param>
/// <param name="OutputPath">The destination path for the baseline file.</param>
/// <param name="Algorithm">The hash algorithm identifier to use.</param>
/// <param name="Format">The baseline file format identifier.</param>
/// <param name="Recursive">Whether to include files in subdirectories.</param>
/// <param name="Storage">The provider used to save the baseline; defaults to local storage.</param>
public sealed record BaselineCreationOptions(
	string InputPath,
	string OutputPath,
	string Algorithm,
	string Format,
	bool Recursive = false,
	BaselineStorageOptions? Storage = null);
