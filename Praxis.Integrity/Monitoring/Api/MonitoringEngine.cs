namespace Praxis.Integrity;

/// <summary>Contains monitoring engine identifiers accepted by the Integrity API.</summary>
public static class MonitoringEngine
{
	/// <summary>Monitors file system change events.</summary>
	public const string EventDriven = "event";
	/// <summary>Checks for changes at polling intervals.</summary>
	public const string Polling = "polling";
}
