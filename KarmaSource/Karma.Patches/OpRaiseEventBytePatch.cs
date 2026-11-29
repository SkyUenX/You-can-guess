using System;
using Il2CppSystem;
using Karma.Core;
using Karma.Extensions;
using Newtonsoft.Json;

namespace Karma.Patches;

internal class OpRaiseEventBytePatch
{
	public static bool Event(byte __0, Object __1)
	{
		try
		{
			Logger.Log(JsonConvert.SerializeObject(Global.FromIl2Cpp<object>(__1), Formatting.Indented));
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
