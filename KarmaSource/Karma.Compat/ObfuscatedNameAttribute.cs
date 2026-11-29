using System;

namespace Karma.Compat;

public class ObfuscatedNameAttribute : Attribute
{
	public string ObfuscatedName;

	public ObfuscatedNameAttribute(string name)
	{
		ObfuscatedName = name;
	}
}
