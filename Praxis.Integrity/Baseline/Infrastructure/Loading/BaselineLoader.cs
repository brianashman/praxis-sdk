using Microsoft.Extensions.Logging;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Baseline.Serialize;
using Praxis.Core.Integrity.Baseline.Storage;

namespace Praxis.Infrastructure.Integrity.Baseline.Loading
{
	internal class BaselineLoader
	{
		private readonly ILogger<BaselineLoader> _logger;
		private readonly IBaselineDeserializerFactory _deserializerFactory;
		private readonly IBaselineStorageProviderFactory _storageProviderFactory;

		public BaselineLoader(
			ILogger<BaselineLoader> logger,
			IBaselineDeserializerFactory deserializerFactory,
			IBaselineStorageProviderFactory storageProviderFactory)
		{
			_logger = logger;
			_deserializerFactory = deserializerFactory;
			_storageProviderFactory = storageProviderFactory;
		}

		public BaselineContext LoadBaseline(
			string path,
			string storageProvider,
			string format,
			StorageProviderOptions? options = null)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(path);
			ArgumentException.ThrowIfNullOrWhiteSpace(storageProvider);
			ArgumentException.ThrowIfNullOrWhiteSpace(format);

			_logger.LogInformation("Loading {Format} baseline from {Path} using {StorageProvider} storage", format, path, storageProvider);
			using var stream = _storageProviderFactory.Create(storageProvider).Load(path, options);
			var baselineDocument = _deserializerFactory.Create(format).Deserialize(stream);
			return new BaselineContext(path, baselineDocument);
		}
	}
}
