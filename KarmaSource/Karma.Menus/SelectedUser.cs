using System;
using Il2Cpp;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.ButtonAPI;
using Karma.Console;
using Karma.Extensions;
using Karma.Modules;
using UnityEngine;

namespace Karma.Menus;

internal class SelectedUser
{
	public static MenuPage Page;

	private static bool _armed;

	private static readonly string[] Menus = new string[6] { "CanvasGroup/Container/Window/QMParent/Body/Menu_SelectedUser_Local", "CanvasGroup/Container/Window/QMParent/Body/Menu_SelectedUser_Remote", "CanvasGroup/Container/Window/QMParent/Body/Menu_SelectedUser_Local(Clone)", "CanvasGroup/Container/Window/QMParent/Body/Menu_SelectedUser_Remote(Clone)", "CanvasGroup/Container/Window/QMParent/Menu_SelectedUser_Local", "CanvasGroup/Container/Window/QMParent/Menu_SelectedUser_Remote" };

	public static void Initialize()
	{
		_armed = true;
	}

	public static void Tick()
	{
		if (!_armed)
		{
			return;
		}
		Transform val = (((Object)(object)APIBase.QuickMenu != (Object)null) ? APIBase.QuickMenu.transform : null);
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		string[] menus = Menus;
		foreach (string text in menus)
		{
			Transform val2 = val.Find(text);
			if (!((Object)(object)val2 == (Object)null))
			{
				Transform val3 = val2.Find("ScrollRect/Viewport/VerticalLayoutGroup") ?? val2.Find("Scrollrect/Viewport/VerticalLayoutGroup");
				if (!((Object)(object)val3 == (Object)null) && !((Object)(object)val3.Find("[Karma] Category_Karma") != (Object)null))
				{
					Build(val3);
				}
			}
		}
	}

	private static void Build(Transform content)
	{
		ButtonCategory buttonCategory = new ButtonCategory(content, "Karma");
		buttonCategory.GameObject.transform.SetSiblingIndex(1);
		if ((Object)(object)buttonCategory.HeaderGameObject != (Object)null)
		{
			buttonCategory.HeaderGameObject.transform.SetSiblingIndex(1);
		}
		buttonCategory.AddSingleButton("Teleport to", () =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position = ((Component)QuickMenuUtils.GetSelectedVRCPlayer()).transform.position;
			}
			catch
			{
			}
		}, "");
		buttonCategory.AddSingleButton("Save Avatar", () =>
		{
			try
			{
				VRCPlayer selectedVRCPlayer = QuickMenuUtils.GetSelectedVRCPlayer();
				if ((Object)(object)selectedVRCPlayer != (Object)null && selectedVRCPlayer.field_Private_ApiAvatar_0 != null)
				{
					AvatarFavorites.KarmaFavorites.AddOrRemove(selectedVRCPlayer.field_Private_ApiAvatar_0);
				}
			}
			catch
			{
			}
		}, "");
		buttonCategory.AddSingleButton("Force Clone", () =>
		{
			try
			{
				VRCPlayer selectedVRCPlayer = QuickMenuUtils.GetSelectedVRCPlayer();
				ApiAvatar val = ((selectedVRCPlayer != null) ? selectedVRCPlayer.field_Private_ApiAvatar_0 : null);
				if (val != null)
				{
					AvatarExtensions.Wear(val);
				}
				else
				{
					VRConsole.Log("Force Clone: no avatar on that player yet.");
				}
			}
			catch (Exception ex)
			{
				VRConsole.Log("Force Clone failed: " + ex.Message);
			}
		}, "");
		buttonCategory.AddSingleButton("More", () =>
		{
			QuickMenuUtils.CaptureSelected();
			KarmaInteract.Page.Open();
		}, "", showJumpBadge: true);
	}
}
