using System;
using Il2CppVRC.SDKBase;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;
using VRC;

namespace Karma.Patches;

internal class RPCPatch
{
	public static bool Event(Player __0, VrcEvent __1, VrcBroadcastType __2, int __3, float __4)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (Config.BlockAllRPCS && (Object)(object)__0 != (Object)(object)PlayerExtensions.GetLocalPlayer())
			{
				if (Config.BlockedRPCsLogs)
				{
					VRConsole.Log("Blocked event " + Global.Colorize(__1.ParameterString) + " from " + Global.Colorize(__0.GetDisplayName()) + ".", VRConsole.Type.RPC);
					Logger.Log("Blocked event " + __1.ParameterString + " from " + __0.GetDisplayName() + ".", Logger.Type.RPC);
				}
				return false;
			}
			if (__1.ParameterString.Contains("ConfigurePortal") && (Object)(object)__0 != (Object)(object)PlayerExtensions.GetLocalPlayer())
			{
				return !Config.AntiPortals;
			}
			if (Config.GlobalTriggers)
			{
				__2 = (VrcBroadcastType)0;
			}
			if (Config.RPCLogs)
			{
				VRConsole.Log(Global.Colorize(__0.GetDisplayName()) + " sent event " + Global.Colorize(__1.ParameterString) + ".", VRConsole.Type.RPC);
				Logger.Log(__0.GetDisplayName() + " sent event " + __1.ParameterString + ".", Logger.Type.RPC);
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
