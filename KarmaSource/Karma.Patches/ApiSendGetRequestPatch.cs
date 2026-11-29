using System.Collections.Generic;
using Il2CppSystem;
using Il2CppVRC.Core;

namespace Karma.Patches;

internal class ApiSendGetRequestPatch
{
	public static bool Event(string __0, ApiContainer __1, Dictionary<string, Object> __2, bool __3 = false, float __4 = 0f, CredentialsBundle __5 = null)
	{
		return true;
	}

	public static bool Get(Action<ApiContainer> __0, Action<ApiContainer> __1, Dictionary<string, Object> __2, bool __3 = false)
	{
		return true;
	}

	public static bool Send(ApiContainer __0, Dictionary<string, Object> __1, bool __2 = false)
	{
		return true;
	}
}
