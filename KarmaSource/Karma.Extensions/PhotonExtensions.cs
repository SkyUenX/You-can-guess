using System;
using System.Collections;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppPhoton.Client;
using Il2CppSystem;
using Karma.Compat;
using Newtonsoft.Json;
using Photon.Client;

namespace Karma.Extensions;

internal static class PhotonExtensions
{
	private static Random rng = new Random();

	public static void OpRaiseEvent(byte eventCode, object content, RaiseEventOptions raiseEventOptions, SendOptions sendOptions)
	{
		Global.ToIl2Cpp<Object>(content);
	}

	public static string GetDisplayName(this Player player)
	{
		return player.GetUser().displayName;
	}

	public static string GetUserId(this Player player)
	{
		return player.GetUser().id;
	}

	public static VRCPlayer GetVRCPlayer(this Player player)
	{
		return player.K_field_Private_Int32_0().GetVRCPlayerByActorId();
	}

	public static Player GetPlayer(this Player player)
	{
		return null;
	}

	public static void Shuffle<T>(this IList<T> list)
	{
		int num = list.Count;
		while (num > 1)
		{
			num--;
			int index = rng.Next(num + 1);
			T value = list[index];
			list[index] = list[num];
			list[num] = value;
		}
	}

	public static Hashtable GetHashtable(this Player player)
	{
		return Global.FromIl2Cpp<Hashtable>((Object)(object)player.K_field_Private_Hashtable_0());
	}

	public static Types.User GetUser(this Player player)
	{
		if (player.GetHashtable().ContainsKey("user"))
		{
			return JsonConvert.DeserializeObject<Types.User>(JsonConvert.SerializeObject(player.GetHashtable()["user"], Formatting.Indented));
		}
		return null;
	}

	public static Types.Avatar GetAvatar(this Player player)
	{
		if (!player.GetHashtable().ContainsKey("avatarDict"))
		{
			return null;
		}
		return JsonConvert.DeserializeObject<Types.Avatar>(JsonConvert.SerializeObject(player.GetHashtable()["avatarDict"], Formatting.Indented));
	}

	public static string GetDisplayName(this Types.User user)
	{
		return user.displayName;
	}

	public static string GetSteamId(this Player player)
	{
		return (string)player.GetHashtable()["steamUserID"];
	}

	public static Player GetPhotonPlayer(this string userId)
	{
		return null;
	}

	public static bool IsInVR(this Player player)
	{
		return (bool)player.GetHashtable()["inVRMode"];
	}

	public static bool IsOnQuest(this Player player)
	{
		if (!(player.GetUser().last_platform == "android"))
		{
			return false;
		}
		return true;
	}
}
