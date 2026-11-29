using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Menus;
using MelonLoader;
using Newtonsoft.Json;

namespace Karma.Modules;

internal class AvatarFavorites
{
	public static AvatarFavorites KarmaFavorites;

	public string Name;

	public string SavePath;

	public List<Types.AvatarJson> Json = new List<Types.AvatarJson>();

	private static MenuPage _page;

	private static ButtonCategory _list;

	private static ScreenButton ScreenAvatarButton
	{
		get
		{
			try
			{
				return ScreenAvatar.AddOrRemoveFavorite;
			}
			catch
			{
				return null;
			}
		}
	}

	public static void Initialize()
	{
		KarmaFavorites = new AvatarFavorites("Karma", Directories.AvatarsPath + "\\Favorites.txt");
	}

	public AvatarFavorites(string name, string path)
	{
		Name = name;
		SavePath = path;
		try
		{
			if (File.Exists(path))
			{
				Json = JsonConvert.DeserializeObject<List<Types.AvatarJson>>(File.ReadAllText(path)) ?? new List<Types.AvatarJson>();
			}
			else
			{
				File.WriteAllText(path, JsonConvert.SerializeObject(Json, Formatting.Indented));
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] avatar favorites: couldn't read " + path + ": " + ex.Message);
			Json = new List<Types.AvatarJson>();
		}
	}

	public void AddOrRemove(ApiAvatar apiAvatar)
	{
		if (apiAvatar == null || string.IsNullOrEmpty(((ApiModel)apiAvatar).id))
		{
			VRConsole.Log("No avatar to save", VRConsole.Type.Warn);
			return;
		}
		bool flag = Json.Any((Types.AvatarJson v) => v.Id == ((ApiModel)apiAvatar).id);
		if (!flag)
		{
			Json.Add(new Types.AvatarJson
			{
				Name = ((ApiContentModel<ApiAvatar>)(object)apiAvatar).name,
				Id = ((ApiModel)apiAvatar).id,
				ThumbnailImageUrl = ((ApiContentModel<ApiAvatar>)(object)apiAvatar).thumbnailImageUrl
			});
			VRConsole.Log("Saved avatar " + ((ApiContentModel<ApiAvatar>)(object)apiAvatar).name);
		}
		else
		{
			Json.RemoveAll((Types.AvatarJson v) => v.Id == ((ApiModel)apiAvatar).id);
			VRConsole.Log("Removed avatar " + ((ApiContentModel<ApiAvatar>)(object)apiAvatar).name);
		}
		try
		{
			if (ScreenAvatarButton != null)
			{
				ScreenAvatarButton.SetText(flag ? "Save" : "Remove");
			}
		}
		catch
		{
		}
		try
		{
			File.WriteAllText(SavePath, JsonConvert.SerializeObject(Json, Formatting.Indented));
		}
		catch
		{
		}
		MainMenuFavorites.Version++;
		UpdateList();
	}

	public static void BuildPage()
	{
		if (_page != null || KarmaFavorites == null)
		{
			return;
		}
		_page = new MenuPage("Avatar Favorites");
		if (MenuPage.ByName.TryGetValue("Avatar Menus", out var value) && value.Categories.Count > 0)
		{
			value.Categories[0].AddSingleButton("Favorites", () =>
			{
				_page.Open();
			}, "Your saved avatars", showJumpBadge: true);
		}
		KarmaFavorites.UpdateList();
	}

	public void UpdateList()
	{
		if (_page == null)
		{
			return;
		}
		try
		{
			if (_list != null)
			{
				_list.Destroy();
			}
			_list = _page.AddCategory($"{Name} [{Json.Count}]");
			foreach (Types.AvatarJson item in Enumerable.Reverse(Json))
			{
				Types.AvatarJson a = item;
				_list.AddSingleButton(string.IsNullOrEmpty(a.Name) ? a.Id : a.Name, () =>
				{
					AvatarExtensions.ChangeAvatar(a.Id);
					VRConsole.Log("Switching to " + (string.IsNullOrEmpty(a.Name) ? a.Id : a.Name));
				}, "Switch into this avatar (" + a.Id + ")");
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] avatar favorites page: " + ex.Message);
		}
	}
}
