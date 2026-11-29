using System.Collections;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.ColorApi;
using Karma.Compat;
using Karma.Core;
using Karma.Exploits;
using Karma.Extensions;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Menus;

internal class KarmaInteract
{
	private static MenuLabel DisplayName;

	private static MenuLabel Status;

	private static MenuLabel Id;

	private static MenuLabel Bio;

	private static MenuLabel WorldId;

	private static MenuLabel WorldName;

	private static MenuLabel AvatarName;

	private static MenuLabel AvatarId;

	private static MenuLabel AvatarAuthorName;

	private static MenuLabel AvatarAuthorId;

	private static MenuLabel HasModerationPower;

	private static MenuLabel ActorID;

	public static MenuPage Page;

	public static bool Attached = false;

	private static VerticalLayoutGroup VerticalGroup;

	private static Dictionary<string, SingleButton> WorldsPage = new Dictionary<string, SingleButton>();

	private static SingleButton _btnAmongUs;

	private static SingleButton _btnPrisonEscape;

	private static SingleButton _btnBlackout;

	private static string _cachedText1;

	private static string _cachedText2;

	private static Color _lastLogColor;

	private static Color _lastTextColor;

	public static void Initialize()
	{
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		Page = new MenuPage("Karma Interact");
		VerticalGroup = ((Component)Page.Content).GetComponent<VerticalLayoutGroup>();
		ButtonCategory buttonCategory = Page.AddCategory("Menus");
		WorldsPage.Add("wrld_858dfdfc-1b48-4e1e-8a43-f0edc611e5fe", buttonCategory.AddSingleButton("Murder 4", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Interact.Page.Open();
		}, "Murder 4"));
		_btnAmongUs = buttonCategory.AddSingleButton("Among Us", () =>
		{
			QuickMenuUtils.CaptureSelected();
			AmongUsInteract.Page.Open();
		}, "Among Us (Patreon exploit)");
		_btnPrisonEscape = buttonCategory.AddSingleButton("Prison Escape", () =>
		{
			QuickMenuUtils.CaptureSelected();
			PrisonEscapeInteract.Page.Open();
		}, "Prison Escape actions on this player");
		_btnBlackout = buttonCategory.AddSingleButton("Blackout", () =>
		{
			QuickMenuUtils.CaptureSelected();
			BlackoutInteract.Page.Open();
		}, "Blackout actions on this player");
		WorldsPage.Add("wrld_6302d5b0-09e1-448e-98bc-753d75480e74", buttonCategory.AddSingleButton("DEFLECT", () =>
		{
			DeflectInteract.Open();
		}, "DEFLECT actions on this player"));
		buttonCategory.AddSingleButton("Player", () =>
		{
			PlayerInteract.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory.AddSingleButton("Avatar", () =>
		{
			try
			{
				ApiAvatar field_Private_ApiAvatar_ = QuickMenuUtils.GetSelectedVRCPlayer().field_Private_ApiAvatar_0;
				if (field_Private_ApiAvatar_ != null)
				{
					SelectedAvatarMenu.Open(new Types.Avatar
					{
						id = ((ApiModel)field_Private_ApiAvatar_).id,
						name = ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).name,
						thumbnailImageUrl = ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).thumbnailImageUrl,
						assetUrl = ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).assetUrl,
						authorId = ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).authorId,
						authorName = ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).authorName,
						releaseStatus = ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).releaseStatus
					});
				}
			}
			catch
			{
			}
		}, "", showJumpBadge: true);
		buttonCategory.AddSingleButton("Lewd", () =>
		{
			LewdInteract.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory.AddSingleButton("Exploits", () =>
		{
			ExploitsInteract.Page.Open();
		}, "", showJumpBadge: true);
		ButtonCategory buttonCategory2 = Page.AddCategory("Information");
		buttonCategory2.AddSingleButton("Copy AvatarID", () =>
		{
			try
			{
				GUIUtility.systemCopyBuffer = QuickMenuUtils.GetSelectedPlayer().GetAvatarId();
			}
			catch
			{
			}
		}, "");
		buttonCategory2.AddSingleButton("Copy UserID", () =>
		{
			try
			{
				GUIUtility.systemCopyBuffer = QuickMenuUtils.GetSelectedPlayer().GetUserId();
			}
			catch
			{
			}
		}, "");
		buttonCategory2.AddSingleButton("Copy Name", () =>
		{
			try
			{
				GUIUtility.systemCopyBuffer = QuickMenuUtils.GetSelectedPlayer().GetDisplayName();
			}
			catch
			{
			}
		}, "");
		foreach (SingleButton value in WorldsPage.Values)
		{
			value.GameObject.SetActive(false);
		}
		_btnAmongUs.GameObject.SetActive(false);
		_btnPrisonEscape.GameObject.SetActive(false);
		_btnBlackout.GameObject.SetActive(false);
		string text = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.LogsColor * 1.5f));
		DisplayName = new MenuLabel(Page, "<color=#" + text + ">Display Name: </color>");
		Status = new MenuLabel(Page, "<color=#" + text + ">Status: </color>");
		Bio = new MenuLabel(Page, "<color=#" + text + ">Bio: </color>");
		ActorID = new MenuLabel(Page, "<color=#" + text + ">Actor Id: </color>");
		Id = new MenuLabel(Page, "<color=#" + text + ">Id: </color>");
		HasModerationPower = new MenuLabel(Page, "<color=#" + text + ">Has Moderation Power: </color>");
		WorldName = new MenuLabel(Page, "<color=#" + text + ">World Name: </color>");
		WorldId = new MenuLabel(Page, "<color=#" + text + ">World Id: </color>");
		AvatarName = new MenuLabel(Page, "<color=#" + text + ">Avatar Name: </color>");
		AvatarId = new MenuLabel(Page, "<color=#" + text + ">Avatar Id: </color>");
		AvatarAuthorName = new MenuLabel(Page, "<color=#" + text + ">Avatar Author Name: </color>");
		AvatarAuthorId = new MenuLabel(Page, "<color=#" + text + ">Avatar Author Id: </color>");
	}

	public static void Refresh()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0 == (Object)null)
			{
				return;
			}
			if (Config.LogsColor != _lastLogColor || Config.TextColor != _lastTextColor)
			{
				_cachedText1 = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.LogsColor * 1.5f));
				_cachedText2 = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.TextColor * 1.5f));
				_lastLogColor = Config.LogsColor;
				_lastTextColor = Config.TextColor;
			}
			string cachedText = _cachedText1;
			string cachedText2 = _cachedText2;
			((HorizontalOrVerticalLayoutGroup)VerticalGroup).spacing = 15f;
			if (AvatarAuthorId == null || !AvatarAuthorId.GameObject.activeInHierarchy)
			{
				return;
			}
			VRCPlayer cachedVRCPlayer = QuickMenuUtils.GetCachedVRCPlayer();
			APIUser val = null;
			try
			{
				val = cachedVRCPlayer._player.K_field_Private_APIUser_0();
			}
			catch
			{
			}
			DisplayName.SetText("<color=#" + cachedText + ">Display Name: </color><color=#" + cachedText2 + ">" + cachedVRCPlayer.GetDisplayName() + "</color>");
			Status.SetText("<color=#" + cachedText + ">Status: </color><color=#" + cachedText2 + ">" + ((val != null) ? val.status : "?") + "</color>");
			Bio.SetText("<color=#" + cachedText + ">Bio: </color><color=#" + cachedText2 + ">?</color>");
			ActorID.SetText($"<color=#{cachedText}>Actor Id: </color><color=#{cachedText2}>{cachedVRCPlayer.GetActorId()}</color>");
			Id.SetText("<color=#" + cachedText + ">Id: </color><color=#" + cachedText2 + ">" + cachedVRCPlayer.GetUserId() + "</color>");
			HasModerationPower.SetText($"<color=#{cachedText}>Has Moderation Power: </color><color=#{cachedText2}>{((val != null) ? val.hasModerationPowers.ToString() : "?")}</color>");
			WorldName.SetText("<color=#" + cachedText + ">World Name: </color><color=#" + cachedText2 + ">" + WorldUtils.GetWorldName() + "</color>");
			WorldId.SetText("<color=#" + cachedText + ">World Id: </color><color=#" + cachedText2 + ">" + WorldUtils.GetWorldId() + "</color>");
			AvatarName.SetText("<color=#" + cachedText + ">Avatar Name: </color><color=#" + cachedText2 + ">" + cachedVRCPlayer.GetAvatarName() + "</color>");
			AvatarId.SetText("<color=#" + cachedText + ">Avatar Id: </color><color=#" + cachedText2 + ">" + cachedVRCPlayer.GetAvatarId() + "</color>");
			string text = "?";
			string text2 = "?";
			try
			{
				ApiAvatar field_Private_ApiAvatar_ = cachedVRCPlayer.field_Private_ApiAvatar_0;
				if (field_Private_ApiAvatar_ != null)
				{
					text = ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).authorName;
					text2 = ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).authorId;
				}
			}
			catch
			{
			}
			AvatarAuthorName.SetText("<color=#" + cachedText + ">Avatar Author Name: </color><color=#" + cachedText2 + ">" + text + "</color>");
			AvatarAuthorId.SetText("<color=#" + cachedText + ">Avatar Author Id: </color><color=#" + cachedText2 + ">" + text2 + "</color>");
		}
		catch
		{
		}
	}

	public static void OnLoaded()
	{
		MelonCoroutines.Start(WaitForRoom());
		static IEnumerator WaitForRoom()
		{
			while (!Object.op_Implicit((Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0) || _btnAmongUs == null)
			{
				yield return null;
			}
			string text = WorldUtils.GetWorldId() ?? "";
			foreach (KeyValuePair<string, SingleButton> item in WorldsPage)
			{
				SingleButton value = item.Value;
				if (value != null)
				{
					GameObject gameObject = value.GameObject;
					if (gameObject != null)
					{
						gameObject.SetActive(text.Length > 0 && item.Key.Contains(text));
					}
				}
			}
			bool active = AmongUsGame.IsAmongUsWorld();
			bool active2 = text == "wrld_14750dd6-26a1-4edb-ae67-cac5bcd9ed6a";
			bool inWorld = BlackoutGame.InWorld;
			SingleButton btnAmongUs = _btnAmongUs;
			if (btnAmongUs != null)
			{
				GameObject gameObject2 = btnAmongUs.GameObject;
				if (gameObject2 != null)
				{
					gameObject2.SetActive(active);
				}
			}
			SingleButton btnPrisonEscape = _btnPrisonEscape;
			if (btnPrisonEscape != null)
			{
				GameObject gameObject3 = btnPrisonEscape.GameObject;
				if (gameObject3 != null)
				{
					gameObject3.SetActive(active2);
				}
			}
			SingleButton btnBlackout = _btnBlackout;
			if (btnBlackout != null)
			{
				GameObject gameObject4 = btnBlackout.GameObject;
				if (gameObject4 != null)
				{
					gameObject4.SetActive(inWorld);
				}
			}
		}
	}
}
