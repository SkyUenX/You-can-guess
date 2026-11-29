using System;
using Il2Cpp;
using Il2CppVRC.Core;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Menus;
using UnityEngine;

namespace Karma.Patches;

internal class OnAvatarIsReadyPatch
{
	private static string LastChange;

	public static bool Event(VRCPlayer __0, ApiAvatar __1, GameObject __2)
	{
		try
		{
			if (LastChange != __0.GetDisplayName() + ":" + ((ApiContentModel<ApiAvatar>)(object)__1).name)
			{
				if (Config.OnAvatarInstantiateLogs)
				{
					VRConsole.Log(Global.Colorize(__0.GetDisplayName()) + " changed avatar to " + Global.Colorize(((ApiContentModel<ApiAvatar>)(object)__1).name) + ".", VRConsole.Type.OnAvatarIsReady);
					Logger.Log(__0.GetDisplayName() + " changed avatar to " + ((ApiContentModel<ApiAvatar>)(object)__1).name + ".", Logger.Type.OnAvatarIsReady);
					LastChange = __0.GetDisplayName() + ":" + ((ApiContentModel<ApiAvatar>)(object)__1).name;
				}
				if (Config.MeshEsp)
				{
					__0._player.EnableMeshESP();
				}
				try
				{
					if (!(((ApiContentModel<ApiAvatar>)(object)__1).releaseStatus == "public"))
					{
						__0.GetKarmaplate().AvatarReleaseTag.SetText("<color=#a10000>Private avatar</color>");
					}
					else
					{
						__0.GetKarmaplate().AvatarReleaseTag.SetText("<color=#00ff6e>Public avatar</color>");
					}
				}
				catch
				{
				}
				AvatarsHistory.Add(__1);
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
