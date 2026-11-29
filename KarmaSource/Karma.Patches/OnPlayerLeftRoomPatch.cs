using System;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using VRC;

namespace Karma.Patches;

internal class OnPlayerLeftRoomPatch
{
	public static bool Event(Player __0)
	{
		try
		{
			if (Config.OnPlayerEnteredRoomLogs)
			{
				VRConsole.Log(Global.Colorize(__0.GetDisplayName()) + " disconnected from the room.", VRConsole.Type.OnPlayerLeftRoom);
				Logger.Log(__0.GetDisplayName() + " disconnected from the room.", Logger.Type.OnPlayerLeftRoom);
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
