using System.Collections.Generic;
using System.IO;
using Il2CppTMPro;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.Compat;
using Karma.Core;
using Karma.Extensions;
using Newtonsoft.Json;
using UnityEngine;
using VRC;

namespace Karma.Menus;

internal class PlayersHistory
{
	public static MenuPage Page;

	public static ButtonCategory Players;

	public static List<Types.User> AllPlayers = new List<Types.User>();

	public static bool Loaded = false;

	public static void Initialize()
	{
		if (JsonConvert.DeserializeObject<List<Types.User>>(File.ReadAllText(Files.PlayersFile)) != null)
		{
			AllPlayers = JsonConvert.DeserializeObject<List<Types.User>>(File.ReadAllText(Files.PlayersFile));
		}
		Page = new MenuPage("Players history");
		Players = Page.AddCategory("");
		Refresh();
		Loaded = true;
	}

	public static void Refresh()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		Page.Categories.Remove(Players);
		foreach (SingleButton single in Players.Singles)
		{
			Object.Destroy((Object)(object)single.GameObject);
		}
		Players.Singles.Clear();
		foreach (Types.User ApiUser in AllPlayers)
		{
			((TMP_Text)Players.AddSingleButton(ApiUser.displayName ?? "", () =>
			{
				QuickMenuExtensions.OpenProfile(ApiUser.id);
			}, "Press to select " + ApiUser.displayName).ButtonText).transform.localPosition = new Vector3(0f, -35f, 0f);
		}
		Page.Categories.Add(Players);
	}

	public static void Add(Player player)
	{
		if (!Loaded)
		{
			return;
		}
		try
		{
			APIUser val = player.K_field_Private_APIUser_0();
			Types.User item = ((val == null) ? new Types.User
			{
				id = player.GetUserId(),
				displayName = player.GetDisplayName()
			} : new Types.User
			{
				id = ((ApiModel)val).id,
				displayName = val.displayName,
				username = val.username,
				obfuscatedEmail = val.obfuscatedEmail,
				last_login = val.last_login,
				avatarId = val.avatarId,
				bio = null,
				status = val.status,
				worldId = val.K_worldId(),
				allowAvatarCopying = val.allowAvatarCopying
			});
			if (AllPlayers.Count > 31)
			{
				AllPlayers.RemoveAt(AllPlayers.Count - 1);
			}
			AllPlayers.Insert(0, item);
			File.WriteAllText(Files.PlayersFile, JsonConvert.SerializeObject(AllPlayers, Formatting.Indented));
			Refresh();
		}
		catch
		{
		}
	}
}
