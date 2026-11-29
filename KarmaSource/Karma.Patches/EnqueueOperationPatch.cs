using System;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppPhoton.Client;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;

namespace Karma.Patches;

internal class EnqueueOperationPatch
{
	public static bool Event(Dictionary<byte, Object> __0, byte __1, SendOptions __2, EgMessageType __3)
	{
		try
		{
			if (__1 == 252)
			{
				Hashtable val = ((Il2CppObjectBase)__0[(byte)251]).Cast<Hashtable>();
				if (val.ContainsKey(Object.op_Implicit("steamUserID")))
				{
					int value = new Random().Next(100000000, 900000000);
					val[Object.op_Implicit("steamUserID")] = Object.op_Implicit($"{value}");
					VRConsole.Log("Spoofed your SteamID: " + Global.Colorize(value.ToString()));
					Logger.Log($"Spoofed your SteamID: {value}");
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
