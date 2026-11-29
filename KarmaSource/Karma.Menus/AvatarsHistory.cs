using System.Collections.Generic;
using System.IO;
using Il2CppTMPro;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.Core;
using Karma.Extensions;
using Newtonsoft.Json;
using UnityEngine;

namespace Karma.Menus;

internal class AvatarsHistory
{
	public static MenuPage Page;

	public static ButtonCategory Avatars;

	public static List<Types.Avatar> AllAvatars = new List<Types.Avatar>();

	public static bool Loaded = false;

	public static void Initialize()
	{
		if (JsonConvert.DeserializeObject<List<Types.Avatar>>(File.ReadAllText(Files.AvatarsFile)) != null)
		{
			AllAvatars = JsonConvert.DeserializeObject<List<Types.Avatar>>(File.ReadAllText(Files.AvatarsFile));
		}
		Page = new MenuPage("Avatars history");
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

	public static void Add(ApiAvatar apiAvatar)
	{
		if (Loaded)
		{
			if (AllAvatars.Count > 31)
			{
				AllAvatars.RemoveAt(AllAvatars.Count - 1);
			}
			Types.Avatar item = new Types.Avatar
			{
				id = ((ApiModel)apiAvatar).id,
				name = ((ApiContentModel<ApiAvatar>)(object)apiAvatar).name,
				thumbnailImageUrl = ((ApiContentModel<ApiAvatar>)(object)apiAvatar).thumbnailImageUrl,
				assetUrl = ((ApiContentModel<ApiAvatar>)(object)apiAvatar).assetUrl,
				authorId = ((ApiContentModel<ApiAvatar>)(object)apiAvatar).authorId,
				authorName = ((ApiContentModel<ApiAvatar>)(object)apiAvatar).authorName,
				platform = ((ApiContentModel<ApiAvatar>)(object)apiAvatar).platform,
				releaseStatus = ((ApiContentModel<ApiAvatar>)(object)apiAvatar).releaseStatus,
				description = ((ApiContentModel<ApiAvatar>)(object)apiAvatar).description
			};
			AllAvatars.Insert(0, item);
			File.WriteAllText(Files.AvatarsFile, JsonConvert.SerializeObject(AllAvatars, Formatting.Indented));
			Refresh();
		}
	}
}
