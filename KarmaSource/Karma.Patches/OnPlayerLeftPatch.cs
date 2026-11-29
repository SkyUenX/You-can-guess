using System;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Photon.Pun;
using UnityEngine;
using VRC;

namespace Karma.Patches;

internal class OnPlayerLeftPatch
{
	public static bool Event(Player __0)
	{
		try
		{
			PlayerExtensions.TotalPlayers--;
			if (Config.JoinLeftLogs)
			{
				VRConsole.Log(Global.Colorize(__0.GetDisplayName()) + " left the room.", VRConsole.Type.OnPlayerLeft);
				Logger.Log(__0.GetDisplayName() + " left the room.", Logger.Type.OnPlayerLeft);
			}
			WorldUtils.PhotonViews.Remove(((Component)__0._vrcplayer).GetComponent<PhotonView>());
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
