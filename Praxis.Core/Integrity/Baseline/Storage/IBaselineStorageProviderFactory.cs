using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Baseline.Storage
{
	public interface IBaselineStorageProviderFactory
	{
		IBaselineStorageProvider Create(string provider);
	}
}
