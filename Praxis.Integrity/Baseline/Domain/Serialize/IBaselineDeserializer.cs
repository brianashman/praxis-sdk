using Praxis.Core.Integrity.Baseline.Models;

namespace Praxis.Core.Integrity.Baseline.Serialize
{
	public interface IBaselineDeserializer
	{
		string Format { get; }
		BaselineDocument Deserialize(Stream stream);
	}
}
