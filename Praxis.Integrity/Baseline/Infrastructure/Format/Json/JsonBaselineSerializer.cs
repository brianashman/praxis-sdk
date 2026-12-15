using Microsoft.Extensions.Logging;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Baseline.Serialize;
using Praxis.Core.Integrity.Identifiers;
using System.Text.Json;

namespace Praxis.Infrastructure.Integrity.Baseline.Format.Json
{
	//Add algorithm support to the baseline metadata after factory pattern is implemented for baseline creation
	internal class JsonBaselineSerializer : IBaselineSerializer
	{
		public string Format => OutputFormat.Json;
		private readonly ILogger<JsonBaselineSerializer> _logger;
		private static readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			WriteIndented = true
		};
		public JsonBaselineSerializer(ILogger<JsonBaselineSerializer> logger)
		{
			_logger = logger;
		}

		public Stream Serialize(BaselineDocument baselineDocument)
		{
			if (baselineDocument is null)
			{
				throw new ArgumentNullException(nameof(baselineDocument));
			}
			try
			{
				// Create a memory stream to hold the serialized JSON data without disposal
				var stream = new MemoryStream();

				_logger.LogInformation("Serializing baseline document to JSON format.");

				JsonSerializer.Serialize(stream, baselineDocument, _serializerOptions);
				stream.Position = 0;

				return stream;
			}
			catch (JsonException ex)
			{
				_logger.LogError("Failed to serialize baseline document to JSON, Error: {Error}.", ex.Message);
				throw;
			}
		}
	}
}
