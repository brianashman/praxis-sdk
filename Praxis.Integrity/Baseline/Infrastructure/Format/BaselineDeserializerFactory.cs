using Praxis.Core.Integrity.Baseline.Serialize;

namespace Praxis.Infrastructure.Integrity.Baseline.Format
{

	internal class BaselineDeserializerFactory : IBaselineDeserializerFactory
	{
		private readonly IEnumerable<IBaselineDeserializer> _deserializers;
		public BaselineDeserializerFactory(IEnumerable<IBaselineDeserializer> deserializers)
		{
			_deserializers = deserializers;
		}

		public IBaselineDeserializer Create(string format)
		{
			var deserializerInstance = _deserializers.FirstOrDefault(p => p.Format.Equals(format, StringComparison.OrdinalIgnoreCase));

			return deserializerInstance ?? throw new ArgumentException($"No storage provider found for identifier '{format}'", nameof(format));
		}
	}
}
