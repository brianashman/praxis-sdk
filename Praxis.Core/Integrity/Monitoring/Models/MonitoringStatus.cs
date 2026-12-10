using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Monitoring.Models
{
	public record MonitoringStatus(MonitoringStatusType Status, string Message, DateTime TimeStamp);
}
