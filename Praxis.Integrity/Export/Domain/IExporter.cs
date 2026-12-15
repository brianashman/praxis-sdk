using Praxis.Core.Integrity.Baseline;

namespace Praxis.Core.Integrity.Export
{
	public interface IExporter
	{
		void Export(BaselineEntry result);
	}
}
