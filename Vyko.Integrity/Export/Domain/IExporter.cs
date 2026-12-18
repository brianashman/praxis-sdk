using Vyko.Core.Integrity.Baseline;

namespace Vyko.Core.Integrity.Export
{
	public interface IExporter
	{
		void Export(BaselineEntry result);
	}
}
