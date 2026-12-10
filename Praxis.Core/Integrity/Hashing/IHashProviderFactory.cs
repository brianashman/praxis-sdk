using System;
using System.Collections.Generic;
using System.Text;

namespace Praxis.Core.Integrity.Hashing
{
	public interface IHashProviderFactory
	{
		IHashProvider Create(string algorithm);
	}
}
