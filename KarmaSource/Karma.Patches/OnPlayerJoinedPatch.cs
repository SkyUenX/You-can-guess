using System;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Menus;
using Karma.Modules;
using Photon.Pun;
using UnityEngine;
using VRC;

namespace Karma.Patches;

internal class OnPlayerJoinedPatch
{
	public static bool Event(Player __0)
	{
		try
		{
			PlayerExtensions.TotalPlayers++;
			if (Config.JoinLeftLogs)
			{
				VRConsole.Log(Global.Colorize(__0.GetDisplayName()) + " joined the room.", VRConsole.Type.OnPlayerJoined);
				Logger.Log(__0.GetDisplayName() + " joined the room.", Logger.Type.OnPlayerJoined);
			}
			if (Config.CapsuleEsp)
			{
				__0.EnableCapsuleESP();
			}
			if (Config.MeshEsp)
			{
				__0.EnableMeshESP();
			}
			Nameplates.Create(__0._vrcplayer);
			PlayersHistory.Add(__0);
			WorldUtils.PhotonViews.Add(((Component)__0._vrcplayer).GetComponent<PhotonView>());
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
