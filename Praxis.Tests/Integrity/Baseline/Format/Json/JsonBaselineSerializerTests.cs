using Microsoft.Extensions.Logging;
using Moq;
using Praxis.Core.Integrity.Baseline;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Identifiers;
using Praxis.Infrastructure.Integrity.Baseline.Format.Json;

namespace Praxis.Tests.Integrity.Baseline.Format.Json
{
	public class JsonBaselineSerializerTests
	{
		private readonly JsonBaselineSerializer _serializer;
		
		public JsonBaselineSerializerTests()
		{
			_serializer = new JsonBaselineSerializer(new Mock<ILogger<JsonBaselineSerializer>>().Object);
		}

		[Fact]
		public void Serialize_ShouldReturnStream_WhenBaselineDocumentIsValid()
		{
			// Arrange
			var baselineDocument = new BaselineDocument
			(
				Metadata: new BaselineMetadata
				(
					OutputFormat: OutputFormat.Json,
					RootPath: @".\test-baseline.json",
					CreatedAt: DateTime.UtcNow,
					IsRecursive: false
				),
				Results: new List<BaselineEntry>
				{
					new BaselineEntry
					{
						Algorithm = AlgorithmType.SHA256,
						Path = "C:\\Test\\file1.txt",
						Hash = "abc123",
						FileName = "file1.txt",
						CreatedAt = DateTime.UtcNow,
						FileSize = 200,
					}
				}
			);
			// Act
			using var resultStream = _serializer.Serialize(baselineDocument);
			// Assert
			Assert.NotNull(resultStream);
			Assert.True(resultStream.Length > 0);
		}

		[Fact]
		public void Serialize_ShouldThrowArgumentNullException_WhenBaselineDocumentIsInvalid()
		{
			// Arrange
			var invalidBaselineDocument = null as BaselineDocument;
			// Act & Assert
			Assert.Throws<ArgumentNullException>(() =>
			{
				using var resultStream = _serializer.Serialize(invalidBaselineDocument!);
			});
		}

		
	}
}
