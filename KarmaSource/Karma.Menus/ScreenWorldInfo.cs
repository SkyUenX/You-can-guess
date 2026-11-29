using Il2CppVRC.Core;
using Karma.Api;
using Karma.Extensions;
using UnityEngine;

namespace Karma.Menus;

internal class ScreenWorldInfo
{
	public static void Initialize()
	{
		ScreenButtonGroup screenButtonGroup = ScreenButtonGroup.Create(ScreenButtonGroup.Menu.WorldInfo, "Karma");
		if (screenButtonGroup == null)
		{
			return;
		}
		screenButtonGroup.AddButton("Copy\nWorld ID", () =>
		{
			try
			{
				GUIUtility.systemCopyBuffer = ((ApiModel)WorldUtils.GetSelectedWorld()).id;
			}
			catch
			{
			}
		});
		screenButtonGroup.AddButton("Copy\nInstance ID", () =>
		{
			try
			{
				GUIUtility.systemCopyBuffer = ((ApiModel)WorldUtils.GetSelectedWorldInstance()).id;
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
