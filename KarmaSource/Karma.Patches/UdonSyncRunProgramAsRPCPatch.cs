using System;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Menus;
using UnityEngine;
using VRC;

namespace Karma.Patches;

internal class UdonSyncRunProgramAsRPCPatch
{
	public static bool Event(string __0, Player __1)
	{
		try
		{
			if (Config.BlockAllUdonEvents)
			{
				if (Config.BlockedUdonEventsLogs)
				{
					VRConsole.Log("Blocked event " + Global.Colorize(__0) + " from " + Global.Colorize(__1.GetDisplayName()) + ".", VRConsole.Type.UdonSyncRunProgramAsRPC);
					Logger.Log("Blocked event " + __0 + " from " + __1.GetDisplayName() + ".", Logger.Type.UdonSyncRunProgramAsRPC);
				}
				return false;
			}
			if (Config.UdonLogs)
			{
				VRConsole.Log(Global.Colorize(__1.GetDisplayName()) + " sent event " + Global.Colorize(__0) + ".", VRConsole.Type.UdonSyncRunProgramAsRPC);
				Logger.Log(__1.GetDisplayName() + " sent event " + __0 + ".", Logger.Type.UdonSyncRunProgramAsRPC);
			}
			if (!(__0 == "SyncFire"))
			{
				if (__0 == "SyncKill" && Murder4.Godmode)
				{
					return false;
				}
			}
			else if (Murder4.GoldenGun && Murder4.IsHoldingDGun && (Object)(object)__1 == (Object)(object)PlayerExtensions.GetLocalPlayer())
			{
				GameObject.Find("Patron skin sound").SendUdonEvent("Play");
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
