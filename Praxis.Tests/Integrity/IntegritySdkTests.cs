using System.Security.Cryptography;
using System.Text.Json;
using Praxis.Core.Integrity.Baseline;
using Praxis.Core.Integrity.Baseline.Models;
using Praxis.Core.Integrity.Identifiers;
using PraxisIntegrity = global::Praxis.Integrity;

namespace Praxis.Tests.IntegritySdk;

public class IntegritySdkTests
{
	[Fact]
	public void StaticApi_CreatesLoadsScansAndMonitorsBaseline()
	{
		var filePath = Path.GetTempFileName();
		var baselinePath = filePath + ".json";
		try
		{
			File.WriteAllText(filePath, "baseline contents");

			var entries = PraxisIntegrity.CreateBaseline(
				filePath,
				PraxisIntegrity.HashAlgorithm.SHA256,
				recursive: false,
				CancellationToken.None).ToArray();

			var entry = Assert.Single(entries);
			Assert.Equal(filePath, entry.Path);
			Assert.Equal(Path.GetFileName(filePath), entry.FileName);
			Assert.Equal("sha256", entry.Algorithm);
			Assert.Equal(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(filePath))), entry.Hash);

			var coreEntries = entries.Select(item => new BaselineEntry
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

			var baseline = PraxisIntegrity.LoadBaseline(baselinePath, PraxisIntegrity.BaselineFormat.Json);
			Assert.Equal(baselinePath, baseline.SourcePath);
			Assert.Equal(PraxisIntegrity.BaselineFormat.Json, baseline.Metadata.Format);
			Assert.Single(baseline.Entries);

			File.AppendAllText(filePath, " changed");
			var alerts = PraxisIntegrity.ScanBaseline(
				baseline,
				PraxisIntegrity.MonitoringMode.Polling,
				CancellationToken.None).ToArray();
			Assert.Contains(alerts, alert => alert.Type == PraxisIntegrity.IntegrityAlertType.HashChanged);

			var statuses = new List<PraxisIntegrity.IntegrityMonitoringStatusType>();
			var monitoredAlerts = PraxisIntegrity.MonitorBaseline(
				baseline,
				PraxisIntegrity.MonitoringMode.Polling,
				intervalSeconds: 0,
				statusChanged: status => statuses.Add(status.Type),
				CancellationToken.None).Take(1).ToArray();
			Assert.Contains(monitoredAlerts, alert => alert.Type == PraxisIntegrity.IntegrityAlertType.HashChanged);
			Assert.Contains(PraxisIntegrity.IntegrityMonitoringStatusType.Started, statuses);
			Assert.Contains(PraxisIntegrity.IntegrityMonitoringStatusType.Stopped, statuses);
		}
		finally
		{
			File.Delete(filePath);
			File.Delete(baselinePath);
		}
	}
}
