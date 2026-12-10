using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Baseline.Models
{
	public record BaselineContext(string Path, BaselineDocument BaselineDocument);
}
