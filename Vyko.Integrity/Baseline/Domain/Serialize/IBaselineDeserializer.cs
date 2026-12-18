using Vyko.Core.Integrity.Baseline.Models;

namespace Vyko.Core.Integrity.Baseline.Serialize
{
	public interface IBaselineDeserializer
	{
		string Format { get; }
		BaselineDocument Deserialize(Stream stream);
	}
}
