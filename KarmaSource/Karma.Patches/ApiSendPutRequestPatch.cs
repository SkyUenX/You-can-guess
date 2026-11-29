using System;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.Core;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;

namespace Karma.Patches;

internal class ApiSendPutRequestPatch
{
	public static bool Event(string __0, ApiContainer __1, Dictionary<string, Object> __2, CredentialsBundle __3)
	{
		try
		{
			if (__0 == "visits" || __0 == "joins")
			{
				if (Config.OfflineSpoof)
				{
					return false;
				}
				if (Config.WorldSpoof)
				{
					string randomInstanceId = WorldUtils.GetRandomInstanceId();
					__2["worldId"] = Object.op_Implicit(randomInstanceId);
					VRConsole.Log("Spoofed world to " + Global.Colorize(randomInstanceId));
					Logger.Log("Spoofed world to " + randomInstanceId);
				}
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
