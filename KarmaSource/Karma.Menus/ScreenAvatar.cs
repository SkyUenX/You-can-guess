using Il2CppVRC.Core;
using Karma.Api;
using Karma.Extensions;
using Karma.Modules;
using UnityEngine;

namespace Karma.Menus;

internal class ScreenAvatar
{
	public static ScreenButton AddOrRemoveFavorite;

	public static void Initialize()
	{
		ScreenButtonGroup screenButtonGroup = ScreenButtonGroup.Create(ScreenButtonGroup.Menu.Avatar, "Karma");
		if (screenButtonGroup == null)
		{
			return;
		}
		AddOrRemoveFavorite = screenButtonGroup.AddButton("Save", () =>
		{
			try
			{
				AvatarFavorites.KarmaFavorites.AddOrRemove(AvatarExtensions.GetSelectedAvatar());
			}
			catch
			{
			}
		});
		screenButtonGroup.AddButton("Search").SetInteractable(interactable: false);
		screenButtonGroup.AddButton("Copy ID", () =>
		{
			try
			{
				GUIUtility.systemCopyBuffer = ((ApiModel)AvatarExtensions.GetSelectedAvatar()).id;
			}
			catch
			{
			}
		});
		screenButtonGroup.AddButton("WIP").SetInteractable(interactable: false);
		screenButtonGroup.AddButton("WIP").SetInteractable(interactable: false);
		screenButtonGroup.AddButton("WIP").SetInteractable(interactable: false);
		screenButtonGroup.AddButton("WIP").SetInteractable(interactable: false);
	}
}
