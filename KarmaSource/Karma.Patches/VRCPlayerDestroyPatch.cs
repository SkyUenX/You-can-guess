using System;
using Il2Cpp;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;

namespace Karma.Patches;

internal class VRCPlayerDestroyPatch
{
	public static bool Event(VRCPlayer __instance)
	{
		try
		{
			if (Config.OnVRCPlayerDestroyLogs)
			{
				VRConsole.Log("VRCPlayer destroyed for " + Global.Colorize(__instance.GetDisplayName()), VRConsole.Type.OnVRCPlayerDestroy);
				Logger.Log("VRCPlayer destroyed for " + __instance.GetDisplayName(), Logger.Type.OnVRCPlayerDestroy);
			}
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
