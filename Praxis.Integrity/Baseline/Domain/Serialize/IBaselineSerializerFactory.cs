namespace Praxis.Core.Integrity.Baseline.Serialize
{
	public interface IBaselineSerializerFactory
	{
		IBaselineSerializer Create(string format);
	}
}
