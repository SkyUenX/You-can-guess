using System.Collections.Generic;
using Il2CppBestHTTP;
using Il2CppBestHTTP.Forms;
using Il2CppSystem;
using Il2CppVRC.Core;

namespace Karma.Patches;

internal class ApiSendRequestPatch
{
	public static bool Event(string __0, HTTPMethods __1, ApiContainer __2, Dictionary<string, Object> __3, bool __4 = true, bool __5 = false, float __6 = 0f, int __7 = 0, CredentialsBundle __8 = null, HTTPFormBase __9 = null)
	{
		return true;
	}
}
