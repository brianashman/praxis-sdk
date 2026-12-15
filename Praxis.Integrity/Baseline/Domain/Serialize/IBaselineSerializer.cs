using Praxis.Core.Integrity.Baseline.Models;

namespace Praxis.Core.Integrity.Baseline.Serialize
{
	public interface IBaselineSerializer
	{
		string Format { get; }
		Stream Serialize(BaselineDocument baselineDocument);
	}
}
