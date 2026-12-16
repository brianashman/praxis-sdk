using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Praxis.Core.Integrity.Baseline;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Baseline.Serialize;
using Praxis.Core.Integrity.Baseline.Storage;
using Praxis.Core.Integrity.Identifiers;
using Praxis.Infrastructure.Integrity.Baseline.Creation;
using CoreBaselineEntry = Praxis.Core.Integrity.Baseline.BaselineEntry;

namespace Praxis.Integrity.Application.Baseline;

internal sealed class CreateBaselineUseCase(
	ILogger<CreateBaselineUseCase> logger,
	IBaselineSerializerFactory serializerFactory,
	IBaselineStorageProviderFactory storageProviderFactory,
	BaselineCreator baselineCreator)
{
	public IEnumerable<CoreBaselineEntry> CreateEntries(
		string path,
		string algorithm,
		bool recursive,
		CancellationToken cancellationToken) =>
		baselineCreator.CreateBaseline(path, algorithm, recursive, cancellationToken);

	public BaselineCreationResult Execute(
		BaselineCreationOptions options,
		StorageProviderOptions? providerOptions,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(options);
		ArgumentException.ThrowIfNullOrWhiteSpace(options.InputPath);
		ArgumentException.ThrowIfNullOrWhiteSpace(options.OutputPath);

		var timer = Stopwatch.StartNew();
		var format = options.Format;
		var storage = options.Storage ?? new BaselineStorageOptions();
		ArgumentException.ThrowIfNullOrWhiteSpace(storage.Provider);

		var outputPath = options.OutputPath;
		if (string.IsNullOrEmpty(Path.GetExtension(outputPath)))
		{
			outputPath = Path.ChangeExtension(outputPath, format);
		}

		if (string.Equals(storage.Provider, StorageProvider.Local, StringComparison.OrdinalIgnoreCase))
		{
			outputPath = Path.GetFullPath(outputPath);
		}

		var entries = CreateEntries(options.InputPath, options.Algorithm, options.Recursive, cancellationToken).ToArray();
		if (entries.Length == 0)
		{
			timer.Stop();
			logger.LogWarning("No baseline data found for {InputPath}.", options.InputPath);
			return new BaselineCreationResult(
				false,
				$"No files were found to save baseline data in: {options.InputPath}",
				0,
				outputPath,
				timer.Elapsed,
				0);
		}

		var metadata = new BaselineMetadata(
			OutputFormat: format,
			RootPath: Path.GetFullPath(options.InputPath),
			CreatedAt: DateTime.UtcNow,
			IsRecursive: options.Recursive);
		var document = new BaselineDocument(metadata, entries);

		try
		{
			logger.LogInformation("Saving baseline to {OutputPath} using {StorageProvider} storage.", outputPath, storage.Provider);
			using var stream = serializerFactory.Create(format).Serialize(document);
			var fileSize = stream.Length;
			storageProviderFactory.Create(storage.Provider).Save(outputPath, stream, providerOptions);
			timer.Stop();
			return new BaselineCreationResult(true, "Baseline created successfully.", entries.Length, outputPath, timer.Elapsed, fileSize);
		}
		catch (Exception exception)
		{
			timer.Stop();
			logger.LogError(exception, "Failed to save baseline to {OutputPath}.", outputPath);
			throw;
		}
	}

}
