namespace Praxis;

public static partial class Integrity
{
	/// <summary>Identifies how baseline monitoring observes file changes.</summary>
	public enum MonitoringMode
	{
		/// <summary>Monitors file system change events.</summary>
		EventDriven,
		/// <summary>Checks for changes at polling intervals.</summary>
		Polling
	}
}
