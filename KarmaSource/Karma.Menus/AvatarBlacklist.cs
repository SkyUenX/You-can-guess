using System.Collections.Generic;
using System.IO;
using System.Linq;
using Il2CppTMPro;
using Karma.Api;
using Karma.Core;
using Karma.Extensions;
using Newtonsoft.Json;
using UnityEngine;

namespace Karma.Menus;

internal class AvatarBlacklist
{
	public static MenuPage Page;

	public static ButtonCategory Avatars;

	public static List<Types.Avatar> AllAvatars = new List<Types.Avatar>();

	public static bool Loaded = false;

	public static void Initialize()
	{
		if (JsonConvert.DeserializeObject<List<Types.Avatar>>(File.ReadAllText(Files.AvatarsBlacklistFile)) != null)
		{
			AllAvatars = JsonConvert.DeserializeObject<List<Types.Avatar>>(File.ReadAllText(Files.AvatarsBlacklistFile));
		}
		Page = new MenuPage("Avatar blacklist");
		Avatars = Page.AddCategory("");
		Refresh();
		Loaded = true;
	}

	public static void Refresh()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		Page.Categories.Remove(Avatars);
		foreach (SingleButton single in Avatars.Singles)
		{
			Object.Destroy((Object)(object)single.GameObject);
		}
		Avatars.Singles.Clear();
		foreach (Types.Avatar Avatar in AllAvatars)
		{
			((TMP_Text)Avatars.AddSingleButton(Avatar.name, () =>
			{
				SelectedAvatarMenu.Open(Avatar);
			}, "Press to select action.").ButtonText).transform.localPosition = new Vector3(0f, -35f, 0f);
		}
		Page.Categories.Add(Avatars);
	}

	public static void Add(Types.Avatar avatar)
	{
		if (Loaded && !AllAvatars.Any((Types.Avatar Avi) => Avi.id == avatar.id))
		{
			AllAvatars.Insert(0, avatar);
			File.WriteAllText(Files.AvatarsBlacklistFile, JsonConvert.SerializeObject(AllAvatars, Formatting.Indented));
			Refresh();
		}
	}

	public static void Remove(Types.Avatar avatar)
	{
		if (!Loaded)
		{
			return;
		}
		Types.Avatar item = new Types.Avatar();
		foreach (Types.Avatar allAvatar in AllAvatars)
		{
			if (allAvatar.id == allAvatar.id)
			{
				item = allAvatar;
			}
		}
		if (AllAvatars.Contains(item))
		{
			AllAvatars.Remove(item);
		}
		File.WriteAllText(Files.AvatarsBlacklistFile, JsonConvert.SerializeObject(AllAvatars, Formatting.Indented));
		Refresh();
	}
}
