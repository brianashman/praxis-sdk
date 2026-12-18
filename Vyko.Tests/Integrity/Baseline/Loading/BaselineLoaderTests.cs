using Microsoft.Extensions.Logging;
using Moq;
using Vyko.Core.Integrity.Baseline.Serialize;
using Vyko.Core.Integrity.Baseline.Storage;
using Vyko.Core.Integrity.Identifiers;
using Vyko.Infrastructure.Integrity.Baseline.Format;
using Vyko.Infrastructure.Integrity.Baseline.Format.Json;
using Vyko.Infrastructure.Integrity.Baseline.Loading;
using Vyko.Infrastructure.Integrity.Baseline.Storage;
using Vyko.Tests.Integrity.Shared;
using System.Text.Json;

namespace Vyko.Tests.Integrity.Baseline.Loading
{
	public class BaselineLoaderTests
	{
		private readonly Mock<ILogger<BaselineLoader>> _logger;
		private readonly Mock<ILogger<JsonBaselineDeserializer>> _baselineDeserializerLogger;


		private readonly BaselineLoader _baselineLoader;
		private readonly JsonBaselineDeserializer _baselineDeserializer;
		private readonly BaselineStorageProviderFactory _baselineStorageProviderFactory = new BaselineStorageProviderFactory(
			new List<IBaselineStorageProvider>
			{
				new LocalBaselineStorageProvider(new Mock<ILogger<LocalBaselineStorageProvider>>().Object),
			}
			);

		public BaselineLoaderTests()
		{
			_logger = new Mock<ILogger<BaselineLoader>>();
			_baselineDeserializerLogger = new Mock<ILogger<JsonBaselineDeserializer>>();

			_baselineDeserializer = new JsonBaselineDeserializer(_baselineDeserializerLogger.Object);

			_baselineLoader = new BaselineLoader(_logger.Object, new BaselineDeserializerFactory(new List<IBaselineDeserializer> { _baselineDeserializer }), _baselineStorageProviderFactory);
		}


		[Fact]
		public void LoadBaseline_ThrowsException_WhenBaselineFileDoesNotExist()
		{
			var testDirectoryPath = String.Empty;
			try
			{
				testDirectoryPath = FileSystemTestUtilities.CreateRandomTestDirectory();
				var nonExistentBaselineFilePath = Path.Combine(testDirectoryPath, "nonexistent_baseline.yml");

				Assert.Throws<FileNotFoundException>(() => _baselineLoader.LoadBaseline(nonExistentBaselineFilePath, StorageProvider.Local, OutputFormat.Json, null));
			}
			finally
			{
				FileSystemTestUtilities.DeleteTestDirectoryRecursive(testDirectoryPath);
			}
		}

		[Fact]
		public void LoadBaseline_ThrowsException_WhenBaselineFileIsInvalid()
		{
			var testDirectoryPath = String.Empty;
			try
			{
				testDirectoryPath = FileSystemTestUtilities.CreateRandomTestDirectory();
				var invalidBaselineFilePath = Path.Combine(testDirectoryPath, "invalid_baseline.txt");
				File.WriteAllText(invalidBaselineFilePath, "This is not a valid baseline file.");

				Assert.Throws<JsonException>(() => _baselineLoader.LoadBaseline(invalidBaselineFilePath, StorageProvider.Local, OutputFormat.Json, null));
			}
			finally
			{
				FileSystemTestUtilities.DeleteTestDirectoryRecursive(testDirectoryPath);
			}
		}
		[Fact]
		public void LoadBaseline_ThrowsException_WhenBaselineFileIsEmpty()
		{
			var testDirectoryPath = String.Empty;
			try
			{
				testDirectoryPath = FileSystemTestUtilities.CreateRandomTestDirectory();
				var emptyBaselineFilePath = Path.Combine(testDirectoryPath, "empty_baseline.txt");
				File.WriteAllText(emptyBaselineFilePath, string.Empty);

				Assert.Throws<JsonException>(() => _baselineLoader.LoadBaseline(emptyBaselineFilePath, StorageProvider.Local, OutputFormat.Json, null));
			}
			finally
			{
				FileSystemTestUtilities.DeleteTestDirectoryRecursive(testDirectoryPath);
			}
		}
	}
}
