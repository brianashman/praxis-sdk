using Vyko.Core.Integrity.Baseline.Models;

namespace Vyko.Core.Integrity.Baseline.Serialize
{
	public interface IBaselineSerializer
	{
		string Format { get; }
		Stream Serialize(BaselineDocument baselineDocument);
	}
}
