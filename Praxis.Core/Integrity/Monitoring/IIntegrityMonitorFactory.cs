using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Monitoring
{
	public interface IIntegrityMonitorFactory
	{
		public IIntegrityMonitor Create(string engine);
	}
}
