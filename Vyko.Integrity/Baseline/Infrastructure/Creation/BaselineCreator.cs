using Microsoft.Extensions.Logging;
using Vyko.Core.Integrity.Baseline;
using Vyko.Core.Integrity.Files;
using Vyko.Core.Integrity.Hashing;

namespace Vyko.Infrastructure.Integrity.Baseline.Creation
{
	internal class BaselineCreator
	{
		private readonly ILogger<BaselineCreator> _logger;
		private readonly IFileProvider _fileProvider;
		private readonly IHashProviderFactory _hashProviderFactory;

		public BaselineCreator(ILogger<BaselineCreator> logger, IFileProvider fileProvider, IHashProviderFactory hashProviderFactory)
		{
			_logger = logger;
			_fileProvider = fileProvider;
			_hashProviderFactory = hashProviderFactory;
		}

		public IEnumerable<BaselineEntry> CreateBaseline(string path, string algorithm, bool isRecursive, CancellationToken cancellationToken)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(path);
			ArgumentException.ThrowIfNullOrWhiteSpace(algorithm);

			IEnumerable<string> paths = File.Exists(path)
				? [path]
				: _fileProvider.EnumeratePaths(
					path,
					isRecursive ? EnumerationSearchOption.AllDirectories : EnumerationSearchOption.RootOnly);

			var hashProvider = _hashProviderFactory.Create(algorithm);
			foreach (var filePath in paths)
			{
				cancellationToken.ThrowIfCancellationRequested();
				_logger.LogDebug("Adding file to baseline: {Path}", filePath);

				using var stream = _fileProvider.OpenRead(filePath);
				var file = new FileInfo(filePath);
				yield return new BaselineEntry
				{
					FileName = file.Name,
					Path = filePath,
					Hash = hashProvider.ComputeHash(stream),
					Algorithm = hashProvider.Algorithm,
					FileSize = file.Length
				};
			}
		}
	}
}
