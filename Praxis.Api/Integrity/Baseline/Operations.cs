using Microsoft.Extensions.Logging.Abstractions;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Baseline.Serialize;
using Praxis.Core.Integrity.Baseline.Storage;
using Praxis.Core.Integrity.Hashing;
using Praxis.Infrastructure.Integrity.Baseline.Creation;
using Praxis.Infrastructure.Integrity.Baseline.Format;
using Praxis.Infrastructure.Integrity.Baseline.Format.Json;
using Praxis.Infrastructure.Integrity.Baseline.Format.Xml;
using Praxis.Infrastructure.Integrity.Baseline.Loading;
using Praxis.Infrastructure.Integrity.Files;
using Praxis.Infrastructure.Integrity.Hashing;
using CoreBaselineContext = Praxis.Core.Integrity.Baseline.Models.BaselineContext;
using InfrastructureStorage = Praxis.Infrastructure.Integrity.Baseline.Storage;

namespace Praxis;

public static partial class Integrity
{
	private static readonly BaselineCreator BaselineCreator = CreateBaselineCreator();
	private static readonly BaselineLoader BaselineLoader = CreateBaselineLoader();

	/// <summary>Creates baseline entries for a file or directory using the selected hash algorithm.</summary>
	/// <param name="path">The file or directory path to process.</param>
	/// <param name="algorithm">The hash algorithm to use.</param>
	/// <param name="recursive">Whether to include files in subdirectories.</param>
	/// <param name="cancellationToken">A token used to cancel baseline entry generation.</param>
	/// <returns>The generated baseline entries.</returns>
	public static IEnumerable<BaselineEntry> CreateBaseline(
		string path,
		HashAlgorithm algorithm,
		bool recursive,
		CancellationToken cancellationToken) =>
		CreateBaselineEntries(path, algorithm, recursive, cancellationToken);

	/// <summary>Loads a baseline from a local file in the specified format.</summary>
	/// <param name="path">The path of the baseline file.</param>
	/// <param name="format">The format of the baseline file.</param>
	/// <returns>The loaded baseline.</returns>
	public static Baseline LoadBaseline(string path, BaselineFormat format) =>
		ToBaseline(
			BaselineLoader.LoadBaseline(path, Core.Integrity.Identifiers.StorageProvider.Local, GetFormatIdentifier(format)),
			format);

	/// <summary>Loads a baseline from Azure Blob Storage in the specified format.</summary>
	/// <param name="blobName">The name of the baseline blob.</param>
	/// <param name="storageAccountName">The Azure Storage account name.</param>
	/// <param name="containerName">The blob container name.</param>
	/// <param name="format">The format of the baseline file.</param>
	/// <returns>The loaded baseline.</returns>
	public static Baseline LoadAzureBaseline(
		string blobName,
		string storageAccountName,
		string containerName,
		BaselineFormat format) =>
		ToBaseline(
			BaselineLoader.LoadBaseline(
				blobName,
				Core.Integrity.Identifiers.StorageProvider.Azure,
				GetFormatIdentifier(format),
				new AzureBlobProviderOptions(storageAccountName, containerName)),
			format);

	private static IEnumerable<BaselineEntry> CreateBaselineEntries(
		string path,
		HashAlgorithm algorithm,
		bool recursive,
		CancellationToken cancellationToken)
	{
		foreach (var entry in BaselineCreator.CreateBaseline(path, GetAlgorithmIdentifier(algorithm), recursive, cancellationToken))
		{
			yield return new BaselineEntry(entry);
		}
	}

	private static Baseline ToBaseline(CoreBaselineContext context, BaselineFormat format) => new(context, format);

	private static BaselineCreator CreateBaselineCreator() => new(
		NullLogger<BaselineCreator>.Instance,
		new FileSystemProvider(NullLogger<FileSystemProvider>.Instance),
		CreateHashProviderFactory());

	private static BaselineLoader CreateBaselineLoader()
	{
		IBaselineDeserializer[] deserializers =
		[
			new JsonBaselineDeserializer(NullLogger<JsonBaselineDeserializer>.Instance),
			new XmlBaselineDeserializer(NullLogger<XmlBaselineDeserializer>.Instance)
		];
		IBaselineStorageProvider[] storageProviders =
		[
			new InfrastructureStorage.LocalBaselineStorageProvider(
				NullLogger<InfrastructureStorage.LocalBaselineStorageProvider>.Instance),
			new InfrastructureStorage.AzureBlobBaselineStorageProvider(
				NullLogger<InfrastructureStorage.AzureBlobBaselineStorageProvider>.Instance)
		];

		return new BaselineLoader(
			NullLogger<BaselineLoader>.Instance,
			new BaselineDeserializerFactory(deserializers),
			new InfrastructureStorage.BaselineStorageProviderFactory(storageProviders));
	}

	private static HashProviderFactory CreateHashProviderFactory() => new(
	[
		new MD5HashProvider(),
		new SHA1HashProvider(),
		new SHA256HashProvider(),
		new SHA384HashProvider(),
		new SHA512HashProvider()
	]);

	private static string GetAlgorithmIdentifier(HashAlgorithm algorithm) => algorithm switch
	{
		HashAlgorithm.MD5 => Core.Integrity.Identifiers.AlgorithmType.MD5,
		HashAlgorithm.SHA1 => Core.Integrity.Identifiers.AlgorithmType.SHA1,
		HashAlgorithm.SHA256 => Core.Integrity.Identifiers.AlgorithmType.SHA256,
		HashAlgorithm.SHA384 => Core.Integrity.Identifiers.AlgorithmType.SHA384,
		HashAlgorithm.SHA512 => Core.Integrity.Identifiers.AlgorithmType.SHA512,
		_ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, null)
	};

	private static string GetFormatIdentifier(BaselineFormat format) => format switch
	{
		BaselineFormat.Json => Core.Integrity.Identifiers.OutputFormat.Json,
		BaselineFormat.Xml => Core.Integrity.Identifiers.OutputFormat.XML,
		_ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
	};
}
