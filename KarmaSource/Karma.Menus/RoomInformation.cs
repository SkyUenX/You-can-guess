using System.Collections.Generic;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.ColorApi;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;
using UnityEngine.UI;
using VRC;

namespace Karma.Menus;

internal class RoomInformation
{
	public static MenuPage Page;

	private static MenuLabel InstanceId;

	private static MenuLabel MaxCapacity;

	private static MenuLabel PlayerCount;

	private static MenuLabel WorldId;

	private static MenuLabel WorldName;

	private static MenuLabel WorldAuthorName;

	private static MenuLabel WorldAuthorId;

	private static VerticalLayoutGroup VerticalGroup;

	public static void Initialize()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		Page = new MenuPage("Room Information");
		VerticalGroup = ((Component)Page.Content).GetComponent<VerticalLayoutGroup>();
		ButtonCategory buttonCategory = Page.AddCategory("");
		buttonCategory.AddSingleButton("Copy\nWorldID", () =>
		{
			GUIUtility.systemCopyBuffer = WorldUtils.GetInstanceId();
		}, "Will copy the WorldID to the clipboard");
		buttonCategory.AddSingleButton("Copy\nWorld name", () =>
		{
			GUIUtility.systemCopyBuffer = WorldUtils.GetWorldName();
		}, "Will copy the World name to the clipboard");
		buttonCategory.AddSingleButton("Copy\nPlayers list", () =>
		{
			try
			{
				List<string> list = new List<string>();
				Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
				while (enumerator.MoveNext())
				{
					try
					{
						Player current = enumerator.Current;
						string value = (current.IsInVR() ? "[VR]" : "[Desktop]");
						try
						{
							if (current.IsOnQuest())
							{
								value = "[Quest]";
							}
						}
						catch
						{
						}
						string value2 = (current.IsMaster() ? " [Master]" : "");
						list.Add($"[{current.GetActorId()}]{value2} {current.GetDisplayName()} {value} {current.GetUserId()}");
					}
					catch
					{
					}
				}
				list.Add("\nCopied player list using KΛRMΛ");
				GUIUtility.systemCopyBuffer = string.Join("\n", list.ToArray());
			}
			catch
			{
			}
		}, "Will copy the player list to the clipboard");
		string text = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.LogsColor));
		WorldName = new MenuLabel(Page, "<color=#" + text + ">World Name: </color>");
		WorldId = new MenuLabel(Page, "<color=#" + text + ">World Id: </color>");
		MaxCapacity = new MenuLabel(Page, "<color=#" + text + ">Max capacity: </color>");
		PlayerCount = new MenuLabel(Page, "<color=#" + text + ">Player count: </color>");
		InstanceId = new MenuLabel(Page, "<color=#" + text + ">Instance Id: </color>");
		WorldAuthorName = new MenuLabel(Page, "<color=#" + text + ">World Author Name: </color>");
		WorldAuthorId = new MenuLabel(Page, "<color=#" + text + ">World Author Id: </color>");
	}

	public static void Refresh()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		APIUser currentUser = APIUser.CurrentUser;
		VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
		string text = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.LogsColor * 1.5f));
		string text2 = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.TextColor * 1.5f));
		if (currentUser != null && (Object)(object)field_Internal_Static_VRCPlayer_ != (Object)null && WorldAuthorId != null && WorldAuthorId.GameObject.activeInHierarchy)
		{
			((HorizontalOrVerticalLayoutGroup)VerticalGroup).spacing = 15f;
			WorldName.SetText("<color=#" + text + ">World Name: </color><color=#" + text2 + ">" + WorldUtils.GetWorldName() + "</color>");
			WorldId.SetText("<color=#" + text + ">World Id: </color><color=#" + text2 + ">" + WorldUtils.GetWorldId() + "</color>");
			MaxCapacity.SetText($"<color=#{text}>Max capacity: </color><color=#{text2}>{RoomManager.field_Internal_Static_ApiWorld_0.capacity * 2}</color>");
			PlayerCount.SetText($"<color=#{text}>Player count: </color><color=#{text2}>{PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.Count}</color>");
			InstanceId.SetText("<color=#" + text + ">Instance Id: </color><color=#" + text2 + ">" + WorldUtils.GetInstanceId() + "</color>");
			WorldAuthorName.SetText("<color=#" + text + ">World Author Name: </color><color=#" + text2 + ">" + WorldUtils.GetWorldAuthorName() + "</color>");
			WorldAuthorId.SetText("<color=#" + text + ">World Author Id: </color><color=#" + text2 + ">" + WorldUtils.GetWorldAuthorId() + "</color>");
		}
	}
}
