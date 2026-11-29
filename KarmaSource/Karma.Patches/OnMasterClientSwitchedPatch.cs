using System;
using Karma.Compat;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using VRC;

namespace Karma.Patches;

internal class OnMasterClientSwitchedPatch
{
	public static Player CurrentMaster;

	public static bool Event(Player __0)
	{
		try
		{
			CurrentMaster = __0.K_field_Private_Int32_0().GetPlayerByActorId();
			_ = Config.MasterTag;
			if (Config.OnMasterClientSwitchedLogs)
			{
				VRConsole.Log("New master is " + Global.Colorize(__0.GetDisplayName()) + ".", VRConsole.Type.OnMasterClientSwitched);
				Logger.Log("New master id " + __0.GetDisplayName() + ".", Logger.Type.OnMasterClientSwitched);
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
