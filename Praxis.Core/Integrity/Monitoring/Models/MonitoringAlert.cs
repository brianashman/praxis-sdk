using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Monitoring.Models
{
	public record MonitoringAlert(
		string Path, AlertType AlertType, 
		string AlertMessage, DateTime Timestamp, DateTime? LastModified,
		string? PreviousValue, string? CurrentValue);
}
