using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Baseline.Models
{
	public record BaselineMetadata (string OutputFormat, string RootPath, DateTime CreatedAt, bool IsRecursive);
}
