using System;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Karma.Core;
using Karma.Extensions;
using Newtonsoft.Json;

namespace Karma.Patches;

internal class OpSetPropertiesPatch
{
	public static bool Event(Hashtable __0, Hashtable __1, Object __2)
	{
		try
		{
			Logger.Log(JsonConvert.SerializeObject(Global.FromIl2Cpp<object>((Object)(object)__0), Formatting.Indented));
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
		return true;
	}
}
