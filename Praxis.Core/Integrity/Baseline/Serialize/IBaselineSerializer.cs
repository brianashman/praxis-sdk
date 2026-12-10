using Praxis.Core.Integrity.Baseline.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Baseline.Serialize
{
	public interface IBaselineSerializer
	{
		string Format { get; }
		Stream Serialize(BaselineDocument baselineDocument);
	}
}
