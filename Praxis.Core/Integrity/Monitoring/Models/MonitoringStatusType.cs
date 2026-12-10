using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Monitoring.Models
{
	public enum MonitoringStatusType
	{
		Started, 
		Stopped,
		IntervalExceeded,
		Error,
	}
}
