using Microsoft.Extensions.Logging;
using Moq;
using Vyko.Core.Integrity.Baseline.Models;
using Vyko.Core.Integrity.Baseline.Serialize;
using Vyko.Core.Integrity.Baseline.Storage;
using Vyko.Core.Integrity.Hashing;
using Vyko.Core.Integrity.Identifiers;
using Vyko.Core.Integrity.Files;
using Vyko.Infrastructure.Integrity.Baseline.Creation;
using Vyko.Infrastructure.Integrity.Baseline.Format;
using Vyko.Infrastructure.Integrity.Baseline.Format.Json;
using Vyko.Infrastructure.Integrity.Baseline.Storage;
using Vyko.Infrastructure.Integrity.Files;
using Vyko.Infrastructure.Integrity.Hashing;

namespace Vyko.Tests.Integrity.Shared
{
	/// <summary> Provides shared baseline test dependencies. </summary>
	/// <remarks>
	/// Provides helper methods for generating test baselines.
	/// Uses JSON serialization and SHA256 hashing by default.
	/// </remarks>
	public static class BaselineTestUtilities
	{
		// Logger Mocks for testing
		private static readonly Mock<ILogger<JsonBaselineSerializer>> _loggerWriterMock = new Mock<ILogger<JsonBaselineSerializer>>();
		private static readonly Mock<ILogger<BaselineCreator>> _loggerCreatorMock = new Mock<ILogger<BaselineCreator>>();
		private static readonly Mock<ILogger<FileSystemProvider>> _loggerFSMock = new Mock<ILogger<FileSystemProvider>>();
		private static readonly Mock<ILogger<LocalBaselineStorageProvider>> _loggerStorageMock = new Mock<ILogger<LocalBaselineStorageProvider>>();
		private static readonly Mock<ILogger<JsonBaselineDeserializer>> _loggerDeserializerMock = new Mock<ILogger<JsonBaselineDeserializer>>();

		//Composition of dependencies for testing purposes
		private static readonly SHA256HashProvider _hashProvider = new SHA256HashProvider();
		private static readonly HashProviderFactory _hashProviderFactory = new HashProviderFactory(new List<IHashProvider> { _hashProvider });
		private static readonly FileSystemProvider _fileSystemProvider = new FileSystemProvider(_loggerFSMock.Object);
		private static readonly BaselineCreator _baselineCreator = new BaselineCreator(_loggerCreatorMock.Object, _fileSystemProvider, _hashProviderFactory);
		private static readonly BaselineSerializerFactory _baselineSerializerFactory = new BaselineSerializerFactory(new List<IBaselineSerializer>
		{
			new JsonBaselineSerializer(_loggerWriterMock.Object)
		});
		private static readonly JsonBaselineDeserializer _baselineDeserializer = new JsonBaselineDeserializer(_loggerDeserializerMock.Object);
		private static readonly BaselineStorageProviderFactory _baselineStorageProviderFactory = new BaselineStorageProviderFactory(
			new List<IBaselineStorageProvider>
			{
				new LocalBaselineStorageProvider(_loggerStorageMock.Object),
			}
			);

		//Methods create baseline using Path.Combine to ensure the path is not set to exe directory
		//but rather the test fixture copy.

		/// <summary>
		/// Creates a Non-Recursive baseline as the specified path
		/// </summary>
		/// <param name="path"></param>
		public static void CreateRootBaselineAtPath(string path, CancellationToken ct)
		{
			CreateBaselineAtPath(path, "currentfolder_baseline.json", isRecursive: false, ct);
		}

		/// <summary>
		/// Creates a recursive baseline at the specified path.
		/// </summary>
		/// <param name="path"></param>
		public static void CreateRecursiveBaselineAtPath(string path, CancellationToken ct)
		{
			CreateBaselineAtPath(path, "allfolder_baseline.json", isRecursive: true, ct);
		}

		/// <summary>
		/// Creates both root and recursive baselines at the specified path.
		/// </summary>
		/// <param name="path"></param>
		public static void CreateAllBaselinesAtPath(string path, CancellationToken ct)
		{
			CreateRootBaselineAtPath(path, ct);
			CreateRecursiveBaselineAtPath(path, ct);
		}

		private static void CreateBaselineAtPath(string path, string fileName, bool isRecursive, CancellationToken cancellationToken)
		{
			var entries = _baselineCreator.CreateBaseline(path, AlgorithmType.SHA256, isRecursive, cancellationToken).ToList();
			var document = new BaselineDocument(
				new BaselineMetadata(OutputFormat.Json, path, DateTime.UtcNow, isRecursive),
				entries);
			using var stream = _baselineSerializerFactory.Create(OutputFormat.Json).Serialize(document);
			_baselineStorageProviderFactory.Create(StorageProvider.Local).Save(Path.Combine(path, fileName), stream);
		}

		public static BaselineContext LoadBaselineContext(string baselinePath)
		{
			using var stream = _baselineStorageProviderFactory.Create(StorageProvider.Local).Load(baselinePath);
			var baselineDocument = _baselineDeserializer.Deserialize(stream);

			return new BaselineContext(baselinePath, baselineDocument);
		}

	}
}
