namespace Vyko.Core.Integrity.Baseline.Serialize
{
	public interface IBaselineDeserializerFactory
	{
		IBaselineDeserializer Create(string format);
	}
}
