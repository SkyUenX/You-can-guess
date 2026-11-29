using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.Core;
using Il2CppVRC.SDKBase;
using Karma.ColorApi;
using Karma.Compat;
using Karma.Modules;
using Photon.Pun;
using UnityEngine;
using VRC;

namespace Karma.Extensions;

internal static class PlayerExtensions
{
	public static int TotalPlayers;

	public static int HeldPickup;

	public static Player GetLocalPlayer()
	{
		return VRCPlayer.field_Internal_Static_VRCPlayer_0._player;
	}

	public static VRCAvatarManager GetAvatarManager(this Player player)
	{
		return player._vrcplayer.field_Private_VRCAvatarManager_0;
	}

	public static VRCAvatarManager GetAvatarManager(this VRCPlayer vrcPlayer)
	{
		return vrcPlayer._player.GetAvatarManager();
	}

	public static GameObject GetHeldPickup()
	{
		foreach (GameObject allPickup in WorldUtils.AllPickups)
		{
			if ((Object)(object)allPickup.GetComponent<PhotonView>() != (Object)null && allPickup.GetComponent<PhotonView>().viewIdField == HeldPickup)
			{
				return allPickup;
			}
		}
		return null;
	}

	public static bool IsMaster(this Player player)
	{
		return player.Method_Public_get_VRCPlayerApi_0().isMaster;
	}

	public static bool IsOnQuest(this Player player)
	{
		try
		{
			APIUser val = player.K_field_Private_APIUser_0();
			return val != null && val.IsOnMobile;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsInVR(this Player player)
	{
		return player.Method_Public_get_VRCPlayerApi_0().IsUserInVR();
	}

	public static bool IsInVR(this VRCPlayer vrcPlayer)
	{
		return vrcPlayer.Method_Public_get_VRCPlayerApi_0().IsUserInVR();
	}

	public static bool IsInstanceOwner(this Player player)
	{
		return player.Method_Public_get_VRCPlayerApi_0().isInstanceOwner;
	}

	public static bool IsModerator(this Player player)
	{
		return player.Method_Public_get_VRCPlayerApi_0().isModerator;
	}

	public static bool IsSuper(this Player player)
	{
		return player.Method_Public_get_VRCPlayerApi_0().isSuper;
	}

	public static void EnableCapsuleESP(this Player player)
	{
		HighlightESP.HighlightCapsule(player, enabled: true);
	}

	public static void DisableCapsuleESP(this Player player)
	{
		HighlightESP.HighlightCapsule(player, enabled: false);
	}

	public static void EnableMeshESP(this Player player)
	{
		HighlightESP.HighlightAvatar(player, enabled: true);
	}

	public static void DisableMeshESP(this Player player)
	{
		HighlightESP.HighlightAvatar(player, enabled: false);
	}

	public static string GetUserId(this Player player)
	{
		try
		{
			APIUser val = player.K_field_Private_APIUser_0();
			if (val != null)
			{
				return ((ApiModel)val).id;
			}
		}
		catch
		{
		}
		try
		{
			return player.Method_Public_get_VRCPlayerApi_0().playerId.ToString();
		}
		catch
		{
		}
		return "?";
	}

	public static string GetUserId(this VRCPlayer vrcPlayer)
	{
		try
		{
			APIUser val = vrcPlayer._player.K_field_Private_APIUser_0();
			if (val != null)
			{
				return ((ApiModel)val).id;
			}
		}
		catch
		{
		}
		try
		{
			return vrcPlayer.Method_Public_get_VRCPlayerApi_0().playerId.ToString();
		}
		catch
		{
		}
		return "?";
	}

	public static string GetDisplayName(this VRCPlayer vrcPlayer)
	{
		try
		{
			return vrcPlayer.Method_Public_get_VRCPlayerApi_0().displayName;
		}
		catch
		{
		}
		try
		{
			APIUser val = vrcPlayer._player.K_field_Private_APIUser_0();
			if (val != null)
			{
				return val.displayName;
			}
		}
		catch
		{
		}
		return "?";
	}

	public static string GetDisplayName(this Player player)
	{
		try
		{
			return player.Method_Public_get_VRCPlayerApi_0().displayName;
		}
		catch
		{
		}
		try
		{
			APIUser val = player.K_field_Private_APIUser_0();
			if (val != null)
			{
				return val.displayName;
			}
		}
		catch
		{
		}
		return "?";
	}

	public static string GetAvatarName(this Player player)
	{
		try
		{
			ApiAvatar field_Private_ApiAvatar_ = player._vrcplayer.field_Private_ApiAvatar_0;
			if (field_Private_ApiAvatar_ != null)
			{
				return ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).name;
			}
		}
		catch
		{
		}
		try
		{
			ApiAvatar val = player.K_prop_ApiAvatar_0();
			if (val != null)
			{
				return ((ApiContentModel<ApiAvatar>)(object)val).name;
			}
		}
		catch
		{
		}
		return "?";
	}

	public static string GetAvatarName(this VRCPlayer vrcPlayer)
	{
		try
		{
			ApiAvatar field_Private_ApiAvatar_ = vrcPlayer.field_Private_ApiAvatar_0;
			if (field_Private_ApiAvatar_ != null)
			{
				return ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).name;
			}
		}
		catch
		{
		}
		try
		{
			ApiAvatar val = vrcPlayer.K_prop_ApiAvatar_0();
			if (val != null)
			{
				return ((ApiContentModel<ApiAvatar>)(object)val).name;
			}
		}
		catch
		{
		}
		return "?";
	}

	public static string GetAvatarId(this Player player)
	{
		try
		{
			ApiAvatar field_Private_ApiAvatar_ = player._vrcplayer.field_Private_ApiAvatar_0;
			if (field_Private_ApiAvatar_ != null)
			{
				return ((ApiModel)field_Private_ApiAvatar_).id;
			}
		}
		catch
		{
		}
		try
		{
			ApiAvatar val = player.K_prop_ApiAvatar_0();
			if (val != null)
			{
				return ((ApiModel)val).id;
			}
		}
		catch
		{
		}
		return "";
	}

	public static string GetAvatarId(this VRCPlayer vrcPlayer)
	{
		try
		{
			ApiAvatar field_Private_ApiAvatar_ = vrcPlayer.field_Private_ApiAvatar_0;
			if (field_Private_ApiAvatar_ != null)
			{
				return ((ApiModel)field_Private_ApiAvatar_).id;
			}
		}
		catch
		{
		}
		try
		{
			ApiAvatar val = vrcPlayer.K_prop_ApiAvatar_0();
			if (val != null)
			{
				return ((ApiModel)val).id;
			}
		}
		catch
		{
		}
		return "";
	}

	public static int GetFrames(this VRCPlayer vrcPlayer)
	{
		try
		{
			PlayerNet playerNet = vrcPlayer.K_prop_PlayerNet_0();
			if ((Object)(object)playerNet != (Object)null && playerNet.prop_Byte_0 != 0)
			{
				return (int)(1000f / (float)(int)playerNet.prop_Byte_0);
			}
		}
		catch
		{
		}
		return 0;
	}

	public static short GetPing(this VRCPlayer vrcPlayer)
	{
		try
		{
			PlayerNet playerNet = vrcPlayer.K_prop_PlayerNet_0();
			if ((Object)(object)playerNet != (Object)null)
			{
				return playerNet.field_Private_Int16_0;
			}
		}
		catch
		{
		}
		return 0;
	}

	public static void SetBotTarget(this Player player)
	{
		PhotonBots.Send($"SetTarget>{player.field_Private_VRCPlayerApi_0.playerId}");
		PhotonBots.Target = player._vrcplayer;
	}

	public static void SetBotTarget(int actorId)
	{
		Player playerByActorId = actorId.GetPlayerByActorId();
		PhotonBots.Send($"SetTarget>{playerByActorId.field_Private_VRCPlayerApi_0.playerId}");
		PhotonBots.Target = playerByActorId._vrcplayer;
	}

	public static void SetBotTarget(this VRCPlayer vrcPlayer)
	{
		PhotonBots.Send($"SetTarget>{vrcPlayer.field_Private_VRCPlayerApi_0.playerId}");
		PhotonBots.Target = vrcPlayer;
	}

	public static Player GetPlayerByActorId(this int actorId)
	{
		Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
		Player current;
		do
		{
			if (enumerator.MoveNext())
			{
				current = enumerator.Current;
				continue;
			}
			return null;
		}
		while (current.field_Private_VRCPlayerApi_0.playerId != actorId);
		return current;
	}

	public static Player GetPlayerByUserId(this string userId)
	{
		try
		{
			Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player current = enumerator.Current;
				try
				{
					APIUser val = current.K_field_Private_APIUser_0();
					if (val != null && ((ApiModel)val).id == userId)
					{
						return current;
					}
				}
				catch
				{
				}
				try
				{
					if (current.Method_Public_get_VRCPlayerApi_0().playerId.ToString() == userId)
					{
						return current;
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static VRCPlayer GetVRCPlayerByActorId(this int actorId)
	{
		Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
		Player current;
		do
		{
			if (enumerator.MoveNext())
			{
				current = enumerator.Current;
				continue;
			}
			return null;
		}
		while (current.field_Private_VRCPlayerApi_0.playerId != actorId);
		return current._vrcplayer;
	}

	public static VRCPlayer GetVRCPlayerByUserId(this string userId)
	{
		try
		{
			Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player current = enumerator.Current;
				try
				{
					APIUser val = current.K_field_Private_APIUser_0();
					if (val != null && ((ApiModel)val).id == userId)
					{
						return current._vrcplayer;
					}
				}
				catch
				{
				}
				try
				{
					if (current.Method_Public_get_VRCPlayerApi_0().playerId.ToString() == userId)
					{
						return current._vrcplayer;
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static VRCPlayer GetMasterVRCPlayer()
	{
		Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Player current = enumerator.Current;
			if (current.IsMaster())
			{
				return current._vrcplayer;
			}
		}
		return null;
	}

	public static Player GetMaster()
	{
		Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Player current = enumerator.Current;
			if (current.IsMaster())
			{
				return current;
			}
		}
		return null;
	}

	public static int GetActorId(this Player player)
	{
		return player.Method_Public_get_VRCPlayerApi_0().playerId;
	}

	public static int GetActorId(this VRCPlayer vrcPlayer)
	{
		return vrcPlayer.Method_Public_get_VRCPlayerApi_0().playerId;
	}

	public static APIUser GetUserInfoPageUser()
	{
		try
		{
			return GameObject.Find("UserInterface/MenuContent/Screens/UserInfo").GetComponent<PageUserInfo>().K_field_Private_APIUser_0();
		}
		catch
		{
			return null;
		}
	}

	public static void CreateNameplate(this Player player)
	{
		Nameplates.Create(player._vrcplayer);
	}

	public static void CreateNameplate(this VRCPlayer vrcPlayer)
	{
		Nameplates.Create(vrcPlayer);
	}

	public static Types.Karmaplate GetKarmaplate(this Player player)
	{
		return Nameplates.Find(player._vrcplayer);
	}

	public static Types.Karmaplate GetKarmaplate(this VRCPlayer vrcPlayer)
	{
		return Nameplates.Find(vrcPlayer);
	}

	public static void SpawnEmoji(int emojiId)
	{
		try
		{
			Object val = emojiId.K_BoxIl2CppObject();
			Networking.RPC((Destination)0, ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).gameObject, "SpawnEmojiRPC", Il2CppReferenceArray<Object>.op_Implicit(new Object[1] { val }));
		}
		catch
		{
		}
	}

	public static string GetPingColored(this Player player)
	{
		return player._vrcplayer.GetPingColored();
	}

	public static string GetPingColored(this VRCPlayer vrcPlayer)
	{
		short ping = vrcPlayer.GetPing();
		string value = "#59D365";
		if (ping < 75 || ping > 150)
		{
			if (ping > 150)
			{
				value = "red";
			}
		}
		else
		{
			value = "#FF7000";
		}
		return $"<color={value}>{ping}</color>";
	}

	public static string GetFramesColored(this Player player)
	{
		return player._vrcplayer.GetFramesColored();
	}

	public static string GetFramesColored(this VRCPlayer vrcPlayer)
	{
		int frames = vrcPlayer.GetFrames();
		string value = "#59D365";
		if (frames < 30 || frames > 80)
		{
			if (frames < 30)
			{
				value = "red";
			}
		}
		else
		{
			value = "#FF7000";
		}
		return $"<color={value}>{frames}</color>";
	}

	public static string GetRank(this VRCPlayer vrcPlayer)
	{
		return vrcPlayer._player.GetRank();
	}

	public static string GetRank(this Player player)
	{
		try
		{
			APIUser val = PlayerUser.Get(player);
			if (val == null || PlayerUser.IsPlaceholder(val) || val.tags == null)
			{
				return "Unknown";
			}
			try
			{
				if (APIUser.CurrentUser != null && APIUser.CurrentUser.friendIDs != null && APIUser.CurrentUser.friendIDs.Contains(((ApiModel)val).id))
				{
					return "Friend";
				}
			}
			catch
			{
			}
			if (val.tags.Contains("admin_moderator"))
			{
				return "Moderator";
			}
			if (val.tags.Contains("admin"))
			{
				return "Admin";
			}
			if (val.tags.Contains("system_legend"))
			{
				return "Legend";
			}
			if (val.tags.Contains("system_trust_legend"))
			{
				return "Veteran";
			}
			if (val.tags.Contains("system_trust_veteran"))
			{
				return "Trusted";
			}
			if (val.tags.Contains("system_trust_trusted"))
			{
				return "Known";
			}
			if (val.tags.Contains("system_trust_known"))
			{
				return "User";
			}
			if (val.tags.Contains("system_trust_basic"))
			{
				return "New";
			}
			if (val.tags.Contains("negative"))
			{
				return "Nuisance";
			}
			return "Visitor";
		}
		catch
		{
			return "Unknown";
		}
	}

	public static Color GetRankColor(this VRCPlayer vrcPlayer)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return vrcPlayer._player.GetRankColor();
	}

	public static Color GetRankColor(this Player player)
	{
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		switch (player.GetRank())
		{
		case "Admin":
			return ColorScheme.Admin;
		case "Trusted":
			return ColorScheme.Trusted;
		case "Nuisance":
			return ColorScheme.Nuisance;
		case "Known":
			return ColorScheme.Known;
		case "New":
			return ColorScheme.NewUser;
		case "Legend":
			return ColorScheme.Legendary;
		case "Friend":
			return ColorScheme.Friend;
		case "Veteran":
		case "Vetran":
			return ColorScheme.Veteran;
		case "User":
			return ColorScheme.User;
		case "Moderator":
			return ColorScheme.Moderator;
		default:
			return ColorScheme.Visitor;
		}
	}
}
