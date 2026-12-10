using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Baseline.Serialize
{
	public interface IBaselineDeserializerFactory
	{
		IBaselineDeserializer Create(string format);
	}
}
