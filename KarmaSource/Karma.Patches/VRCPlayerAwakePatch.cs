using System;
using Il2Cpp;
using Karma.Console;
using Karma.Core;

namespace Karma.Patches;

internal class VRCPlayerAwakePatch
{
	public static void Event(VRCPlayer __instance)
	{
		try
		{
			if (Config.OnVRCPlayerAwakeLogs)
			{
				VRConsole.Log("New VRCPlayer created.", VRConsole.Type.OnVRCPlayerAwake);
				Logger.Log("New VRCPlayer created.", Logger.Type.OnVRCPlayerAwake);
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}
}
