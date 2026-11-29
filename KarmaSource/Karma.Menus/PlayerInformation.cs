using System;
using Il2Cpp;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.ColorApi;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Menus;

internal class PlayerInformation
{
	public static MenuPage Page;

	private static MenuLabel DisplayName;

	private static MenuLabel UserName;

	private static MenuLabel Id;

	private static MenuLabel Email;

	private static MenuLabel WorldId;

	private static MenuLabel WorldName;

	private static MenuLabel AvatarName;

	private static MenuLabel AvatarId;

	private static MenuLabel AvatarAuthorName;

	private static MenuLabel AvatarAuthorId;

	private static VerticalLayoutGroup VerticalGroup;

	public static void Initialize()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		Page = new MenuPage("Player Information");
		VerticalGroup = ((Component)Page.Content).GetComponent<VerticalLayoutGroup>();
		ButtonCategory buttonCategory = Page.AddCategory("");
		buttonCategory.AddSingleButton("Copy\nUserID", () =>
		{
			try
			{
				GUIUtility.systemCopyBuffer = ((APIUser.CurrentUser != null) ? ((ApiModel)APIUser.CurrentUser).id : "?");
			}
			catch
			{
			}
		}, "Will copy your UserID to the clipboard");
		buttonCategory.AddSingleButton("Copy\nAvatarID", () =>
		{
			try
			{
				GUIUtility.systemCopyBuffer = VRCPlayer.field_Internal_Static_VRCPlayer_0.GetAvatarId();
			}
			catch
			{
			}
		}, "Will copy your AvatarID to the clipboard");
		buttonCategory.AddSingleButton("Copy\nWorldID", () =>
		{
			GUIUtility.systemCopyBuffer = WorldUtils.GetInstanceId();
		}, "Will copy the current WorldID to the clipboard");
		string text = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.LogsColor));
		DisplayName = new MenuLabel(Page, "<color=#" + text + ">Display Name: </color>");
		UserName = new MenuLabel(Page, "<color=#" + text + ">Username: </color>");
		Email = new MenuLabel(Page, "<color=#" + text + ">Email: </color>");
		Id = new MenuLabel(Page, "<color=#" + text + ">Id: </color>");
		WorldName = new MenuLabel(Page, "<color=#" + text + ">World Name: </color>");
		WorldId = new MenuLabel(Page, "<color=#" + text + ">World Id: </color>");
		AvatarName = new MenuLabel(Page, "<color=#" + text + ">Avatar Name: </color>");
		AvatarId = new MenuLabel(Page, "<color=#" + text + ">Avatar Id: </color>");
		AvatarAuthorName = new MenuLabel(Page, "<color=#" + text + ">Avatar Author Name: </color>");
		AvatarAuthorId = new MenuLabel(Page, "<color=#" + text + ">Avatar Author Id: </color>");
	}

	private static string V(Func<object> get)
	{
		try
		{
			object obj = get();
			return (obj == null) ? "?" : obj.ToString();
		}
		catch
		{
			return "?";
		}
	}

	public static void Refresh()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		APIUser currentUser = APIUser.CurrentUser;
		VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
		string text = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.LogsColor * 1.5f));
		string text2 = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.TextColor * 1.5f));
		if (currentUser != null && (Object)(object)field_Internal_Static_VRCPlayer_ != (Object)null && AvatarAuthorId != null && AvatarAuthorId.GameObject.activeInHierarchy)
		{
			((HorizontalOrVerticalLayoutGroup)VerticalGroup).spacing = 15f;
			ApiAvatar avatar = null;
			try
			{
				avatar = field_Internal_Static_VRCPlayer_.field_Private_ApiAvatar_0;
			}
			catch
			{
			}
			DisplayName.SetText("<color=#" + text + ">Display Name: </color><color=#" + text2 + ">" + V(() => currentUser.displayName) + "</color>");
			UserName.SetText("<color=#" + text + ">Username: </color><color=#" + text2 + ">" + V(() => currentUser.username) + "</color>");
			Email.SetText("<color=#" + text + ">Email: </color><color=#" + text2 + ">" + V(() => currentUser.obfuscatedEmail) + "</color>");
			Id.SetText("<color=#" + text + ">Id: </color><color=#" + text2 + ">" + V(() => ((ApiModel)currentUser).id) + "</color>");
			WorldName.SetText("<color=#" + text + ">World Name: </color><color=#" + text2 + ">" + V(() => WorldUtils.GetWorldName()) + "</color>");
			WorldId.SetText("<color=#" + text + ">World Id: </color><color=#" + text2 + ">" + V(() => WorldUtils.GetWorldId()) + "</color>");
			AvatarName.SetText("<color=#" + text + ">Avatar Name: </color><color=#" + text2 + ">" + V(() => field_Internal_Static_VRCPlayer_.GetAvatarName()) + "</color>");
			AvatarId.SetText("<color=#" + text + ">Avatar Id: </color><color=#" + text2 + ">" + V(() => field_Internal_Static_VRCPlayer_.GetAvatarId()) + "</color>");
			AvatarAuthorName.SetText("<color=#" + text + ">Avatar Author Name: </color><color=#" + text2 + ">" + V(() => (avatar == null) ? "?" : ((ApiContentModel<ApiAvatar>)(object)avatar).authorName) + "</color>");
			AvatarAuthorId.SetText("<color=#" + text + ">Avatar Author Id: </color><color=#" + text2 + ">" + V(() => (avatar == null) ? "?" : ((ApiContentModel<ApiAvatar>)(object)avatar).authorId) + "</color>");
		}
	}
}
