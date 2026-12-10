using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Baseline.Storage
{
	public interface IBaselineStorageProvider
	{
		string Identifier { get; }
		void Save(string path, Stream data, StorageProviderOptions? options = null);
		Stream Load(string path, StorageProviderOptions? options = null);
	}
}
