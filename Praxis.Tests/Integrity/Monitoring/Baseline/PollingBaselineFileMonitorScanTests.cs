using Microsoft.Extensions.Logging;
using Moq;
using Praxis.Core.Integrity.Baseline;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Hashing;
using Praxis.Infrastructure.Integrity.Baseline.Format.Json;
using Praxis.Infrastructure.Integrity.Hashing;
using Praxis.Infrastructure.Integrity.Monitoring.Baseline;
using Praxis.Tests.Integrity.Models;
using Praxis.Tests.Integrity.Shared;

namespace Praxis.Tests.Integrity.Monitoring.Baseline
{
	public class PollingBaselineFileMonitorScanTests
	{
		private readonly Mock<ILogger<PollingBaselineFileMonitor>> _monitorLoggerMock;

		private readonly IHashProviderFactory _hashProviderFactory;
		private readonly TimeSpan _timeout = TimeSpan.FromSeconds(10);

		private readonly PollingBaselineFileMonitor _baselineFileMonitor;


		public PollingBaselineFileMonitorScanTests()
		{
			_monitorLoggerMock = new Mock<ILogger<PollingBaselineFileMonitor>>();
			_hashProviderFactory = new HashProviderFactory(new List<IHashProvider>() { new SHA256HashProvider() });

			_baselineFileMonitor = new PollingBaselineFileMonitor(_monitorLoggerMock.Object, _hashProviderFactory);
		}

		private void DisposeTestEnvironment(string directory) => FileSystemTestUtilities.DeleteTestDirectoryRecursive(directory);

		//Private methods for PollingBaselineFileMonitor constitute the internal class implementation and will not be tested.
		//Each method has its own cts and test directories to ensure isolation and avoid interference between tests.
		
		[Fact]
		public void Scan_DetectsModifications_RootBaselineFile()
		{
			using var cts = new CancellationTokenSource(_timeout);
			var testDirectoryPath = String.Empty;
			const SearchOption searchOption = SearchOption.TopDirectoryOnly;
			try
			{
				var environment = MonitoringTestUtilities.CreateTestEnvironment(searchOption, BaselineCreationOption.RootOnly, TestOperation.Modify, cts.Token);
				testDirectoryPath = environment.tempEnvPath;

				var filesChanged = environment.modifiedFiles;
				var baselineFilePath = MonitoringTestUtilities.GetCurrentDirectoryBaselinePath(testDirectoryPath);

				var baselineContext = BaselineTestUtilities.LoadBaselineContext(baselineFilePath);

				var expectedResults = filesChanged.Select(file => Path.GetFileName(file)).ToHashSet();
				var scanResults = _baselineFileMonitor.Scan(baselineContext, cts.Token)
					.Select(r => Path.GetFileName(r.Path))
					.ToHashSet();
				//Assert that the scan results contain the expected modified files
				Assert.Equal(expectedResults, scanResults);
			}
			finally
			{
				DisposeTestEnvironment(testDirectoryPath);
			}
		}

		[Fact]
		public void Scan_DetectsModifications_RecursiveBaselineFile()
		{
			using var cts = new CancellationTokenSource(_timeout);
			string testDirectoryPath = String.Empty;
			const SearchOption searchOption = SearchOption.AllDirectories;
			try
			{
				var environment = MonitoringTestUtilities.CreateTestEnvironment(searchOption, BaselineCreationOption.RecursiveOnly, TestOperation.Modify, cts.Token);
				testDirectoryPath = environment.tempEnvPath;

				var filesChanged = environment.modifiedFiles;
				var baselineFilePath = MonitoringTestUtilities.GetRecursiveDirectoryBaselinePath(testDirectoryPath);

				var baselineContext = BaselineTestUtilities.LoadBaselineContext(baselineFilePath);

				var expectedResults = filesChanged.Select(file => Path.GetFileName(file)).ToHashSet();
				var scanResults = _baselineFileMonitor.Scan(baselineContext, cts.Token)
					.Select(r => Path.GetFileName(r.Path))
					.ToHashSet();

				//Assert that the scan results contain the expected modified files
				Assert.Equal(expectedResults, scanResults);

			}
			finally
			{
				DisposeTestEnvironment(testDirectoryPath);
			}
		}
		[Fact]
		public void Scan_DetectsDeletions_RootBaselineFile()
		{
			using var cts = new CancellationTokenSource(_timeout);
			var testDirectoryPath = String.Empty;
			const SearchOption searchOption = SearchOption.TopDirectoryOnly;
			try
			{
				var environment = MonitoringTestUtilities.CreateTestEnvironment(searchOption, BaselineCreationOption.RootOnly, TestOperation.Delete, cts.Token);
				
				testDirectoryPath = environment.tempEnvPath;
				var filesChanged = environment.modifiedFiles;

				var baselineFilePath = MonitoringTestUtilities.GetCurrentDirectoryBaselinePath(testDirectoryPath);
				var baselineContext = BaselineTestUtilities.LoadBaselineContext(baselineFilePath);


				var expectedResults = filesChanged.Select(file => Path.GetFileName(file)).ToHashSet();
				var scanResults = _baselineFileMonitor.Scan(baselineContext, cts.Token)
					.Select(r => Path.GetFileName(r.Path))
					.ToHashSet();
				//Assert that the scan results contain the expected deleted files
				Assert.Equal(expectedResults, scanResults);
			}
			finally
			{
				DisposeTestEnvironment(testDirectoryPath);
			}
		}
		[Fact]
		public void Scan_DetectsDeletions_RecursiveBaselineFile()
		{
			using var cts = new CancellationTokenSource(_timeout);
			var testDirectoryPath = String.Empty;
			const SearchOption searchOption = SearchOption.AllDirectories;
			try
			{
				var environment = MonitoringTestUtilities.CreateTestEnvironment(searchOption, BaselineCreationOption.RecursiveOnly, TestOperation.Delete, cts.Token);

				testDirectoryPath = environment.tempEnvPath;
				var filesChanged = environment.modifiedFiles;

				var baselineFilePath = MonitoringTestUtilities.GetRecursiveDirectoryBaselinePath(testDirectoryPath);
				var baselineContext = BaselineTestUtilities.LoadBaselineContext(baselineFilePath);

				var expectedResults = filesChanged.Select(file => Path.GetFileName(file)).ToHashSet();
				var scanResults = _baselineFileMonitor.Scan(baselineContext, cts.Token)
					.Select(r => Path.GetFileName(r.Path))
					.ToHashSet();
				//Assert that the scan results contain the expected deleted files
				Assert.Equal(expectedResults, scanResults);
			}
			finally
			{
				DisposeTestEnvironment(testDirectoryPath);
			}
		}
		[Fact]
		public void Scan_ThrowsException_WhenCancellationIsRequested()
		{
			using var cts = new CancellationTokenSource();

			BaselineContext baselineContext = new BaselineContext
			(
				Path: "test-baseline.yml",
				BaselineDocument: new BaselineDocument(new BaselineMetadata("", @".\test-baseline.yml", DateTime.Now, false), new List<BaselineEntry>())
			);

			cts.Cancel(); 
			Assert.Throws<OperationCanceledException>(() => _baselineFileMonitor.Scan(baselineContext, cts.Token).ToList());
			var testDirectoryPath = String.Empty;
		}
	}
}
