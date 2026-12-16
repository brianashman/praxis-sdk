using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Baseline.Storage;
using Praxis.Core.Integrity.Identifiers;
using Praxis.Integrity;
using CoreBaselineEntry = Praxis.Core.Integrity.Baseline.BaselineEntry;
using IntegrityHashAlgorithm = Praxis.Integrity.HashAlgorithm;

namespace Praxis.Tests.IntegritySdk;

public class IntegritySdkTests
{
	[Fact]
	public void CreateBaselineFile_SavesBaselineToRequestedPath()
	{
		var services = new ServiceCollection();
		services.AddPraxisIntegrity();
		using var provider = services.BuildServiceProvider();
		var integrity = provider.GetRequiredService<IIntegrityService>();

		var inputPath = Path.GetTempFileName();
		var outputPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
		var expectedOutputPath = outputPath + ".json";
		try
		{
			File.WriteAllText(inputPath, "baseline contents");

			var result = integrity.CreateBaselineFile(
				new BaselineCreationOptions(inputPath, outputPath, IntegrityHashAlgorithm.SHA256, BaselineFormat.Json),
				CancellationToken.None);

			Assert.True(result.IsSuccess);
			Assert.Equal(expectedOutputPath, result.OutputPath);
			Assert.True(File.Exists(expectedOutputPath));
			Assert.True(result.BaselineFileSize > 0);
			Assert.Single(integrity.LoadBaseline(expectedOutputPath, BaselineFormat.Json).Entries);
		}
		finally
		{
			File.Delete(inputPath);
			File.Delete(expectedOutputPath);
		}
	}

	[Fact]
	public void CreateBaselineFile_UsesConfiguredStorageProviderForCreateAndLoad()
	{
		var storageProvider = new MemoryBaselineStorageProvider();
		var services = new ServiceCollection();
		services.AddPraxisIntegrity();
		services.AddSingleton<IBaselineStorageProvider>(storageProvider);
		using var provider = services.BuildServiceProvider();
		var integrity = provider.GetRequiredService<IIntegrityService>();
		var inputPath = Path.GetTempFileName();
		var storageOptions = new MemoryBaselineStorageOptions();
		try
		{
			File.WriteAllText(inputPath, "baseline contents");

			var result = integrity.CreateBaselineFile(
				new BaselineCreationOptions(
					inputPath,
					"baseline",
					IntegrityHashAlgorithm.SHA256,
					BaselineFormat.Json,
					Storage: new BaselineStorageOptions("memory", storageOptions)),
				CancellationToken.None);

			Assert.True(result.IsSuccess);
			Assert.Equal("baseline.json", result.OutputPath);
			Assert.Equal("baseline.json", storageProvider.SavedPath);
			Assert.Same(storageOptions, storageProvider.SavedOptions);
			Assert.Single(integrity.LoadBaseline(
				result.OutputPath,
				BaselineFormat.Json,
				new BaselineStorageOptions("memory", storageOptions)).Entries);
			Assert.Same(storageOptions, storageProvider.LoadedOptions);
			Assert.Empty(integrity.ScanBaseline(
				result.OutputPath,
				MonitoringEngine.Polling,
				new BaselineStorageOptions("memory", storageOptions)));
			Assert.Same(storageOptions, storageProvider.LoadedOptions);
		}
		finally
		{
			File.Delete(inputPath);
		}
	}

	[Fact]
	public void AddPraxisIntegrity_ResolvesServiceThatCreatesLoadsScansAndMonitorsBaseline()
	{
		var services = new ServiceCollection();
		services.AddPraxisIntegrity();
		using var provider = services.BuildServiceProvider();
		var integrity = provider.GetRequiredService<IIntegrityService>();

		var filePath = Path.GetTempFileName();
		var baselinePath = filePath + ".json";
		try
		{
			File.WriteAllText(filePath, "baseline contents");

			var entries = integrity.CreateBaseline(
				filePath,
				IntegrityHashAlgorithm.SHA256,
				recursive: false,
				CancellationToken.None).ToArray();

			var entry = Assert.Single(entries);
			Assert.Equal(filePath, entry.Path);
			Assert.Equal(Path.GetFileName(filePath), entry.FileName);
			Assert.Equal("sha256", entry.Algorithm);
			Assert.Equal(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(filePath))), entry.Hash);

			var coreEntries = entries.Select(item => new CoreBaselineEntry
			{
				FileName = item.FileName,
				Path = item.Path,
				Hash = item.Hash,
				Algorithm = item.Algorithm,
				FileSize = item.FileSize,
				CreatedAt = item.CreatedAt
			}).ToArray();
			var document = new BaselineDocument(
				new BaselineMetadata(OutputFormat.Json, Path.GetDirectoryName(filePath)!, DateTime.UtcNow, false),
				coreEntries);
			File.WriteAllText(baselinePath, JsonSerializer.Serialize(document));

			var baseline = integrity.LoadBaseline(baselinePath, BaselineFormat.Json);
			Assert.Equal(baselinePath, baseline.SourcePath);
			Assert.Equal(BaselineFormat.Json, baseline.Metadata.Format);
			Assert.Single(baseline.Entries);

			File.AppendAllText(filePath, " changed");
			var alerts = integrity.ScanBaseline(
				baselinePath,
				MonitoringEngine.Polling,
				cancellationToken: CancellationToken.None).ToArray();
			Assert.Contains(alerts, alert => alert.Type == IntegrityAlertType.HashChanged);

			var statuses = new List<string>();
			var monitoredAlerts = integrity.MonitorBaseline(
				baselinePath,
				MonitoringEngine.Polling,
				intervalSeconds: 0,
				eventListener: status => statuses.Add(status.Type),
				cancellationToken: CancellationToken.None).Take(1).ToArray();
			Assert.Contains(monitoredAlerts, alert => alert.Type == IntegrityAlertType.HashChanged);
			Assert.Contains(IntegrityMonitoringStatusType.Started, statuses);
			Assert.Contains(IntegrityMonitoringStatusType.Stopped, statuses);
		}
		finally
		{
			File.Delete(filePath);
			File.Delete(baselinePath);
		}
	}

	private sealed record MemoryBaselineStorageOptions : StorageProviderOptions;

	private sealed class MemoryBaselineStorageProvider : IBaselineStorageProvider
	{
		private byte[]? _data;

		public string Identifier => "memory";
		public string? SavedPath { get; private set; }
		public StorageProviderOptions? SavedOptions { get; private set; }
		public StorageProviderOptions? LoadedOptions { get; private set; }

		public void Save(string path, Stream data, StorageProviderOptions? options = null)
		{
			SavedPath = path;
			SavedOptions = options;
			using var buffer = new MemoryStream();
			data.CopyTo(buffer);
			_data = buffer.ToArray();
		}

		public Stream Load(string path, StorageProviderOptions? options = null)
		{
			LoadedOptions = options;
			return _data is null ? throw new FileNotFoundException() : new MemoryStream(_data);
		}
	}
}
