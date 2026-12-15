using Microsoft.Extensions.Logging;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Baseline.Serialize;
using Praxis.Core.Integrity.Identifiers;
using System.Text.Json;

namespace Praxis.Infrastructure.Integrity.Baseline.Format.Json
{
	// Algorithm is autosupplied via DI container temporarily for baselinecreator.
	// This class is responsible for saving and loading baseline data in JSON format.
	internal class JsonBaselineDeserializer : IBaselineDeserializer
	{
		public string Format => OutputFormat.Json;

		private readonly ILogger<JsonBaselineDeserializer> _logger;
		private static readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			WriteIndented = true
		};
		public JsonBaselineDeserializer(ILogger<JsonBaselineDeserializer> logger)
		{
			_logger = logger;
		}

		public BaselineDocument Deserialize(Stream stream)
		{
			var serializerOptions = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true,
				WriteIndented = true
			};

			_logger.LogInformation("Loading baseline from stream.");

			BaselineDocument? scanResults;
			try
			{
				scanResults = JsonSerializer.Deserialize<BaselineDocument>(stream, _serializerOptions);
			}
			catch (JsonException ex)
			{
				_logger.LogError("Failed to deserialize baseline file, Error: {Error}.", ex.Message);
				throw;
			}
			return scanResults ?? throw new InvalidOperationException("Failed to load baseline.");
		}
	}
}
