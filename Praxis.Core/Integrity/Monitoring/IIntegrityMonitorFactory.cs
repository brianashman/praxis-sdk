namespace Praxis.Core.Integrity.Monitoring
{
	public interface IIntegrityMonitorFactory
	{
		public IIntegrityMonitor Create(string engine);
	}
}
