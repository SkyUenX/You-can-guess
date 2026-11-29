using Il2Cpp;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.ColorApi;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Menus;

internal class CurrentAvatar
{
	private static MenuLabel AvatarVersion;

	private static MenuLabel AvatarUnityVersion;

	private static MenuLabel AvatarName;

	private static MenuLabel AvatarId;

	private static MenuLabel AvatarAuthorName;

	private static MenuLabel AvatarAuthorId;

	private static VerticalLayoutGroup VerticalGroup;

	public static MenuPage Page;

	public static void Initialize()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Page = new MenuPage("Current Avatar");
		VerticalGroup = ((Component)Page.Content).GetComponent<VerticalLayoutGroup>();
		Page.AddCategory("").AddToggleButton("Hide", () =>
		{
			Config.HideAvatar = true;
		}, () =>
		{
			Config.HideAvatar = false;
			((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0.GetAvatarManager()).gameObject.SetActive(true);
		}, "Will hide your avatar while toggled on.");
		Page.AddCategory("Information");
		string text = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.LogsColor));
		AvatarName = new MenuLabel(Page, "<color=#" + text + ">Name: </color>");
		AvatarId = new MenuLabel(Page, "<color=#" + text + ">Id: </color>");
		AvatarAuthorName = new MenuLabel(Page, "<color=#" + text + ">Author Name: </color>");
		AvatarAuthorId = new MenuLabel(Page, "<color=#" + text + ">Author Id: </color>");
		AvatarVersion = new MenuLabel(Page, "<color=#" + text + ">Version: </color>");
		AvatarUnityVersion = new MenuLabel(Page, "<color=#" + text + ">Unity Version: </color>");
	}

	public static void Refresh()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
		string text = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.LogsColor * 1.5f));
		string text2 = ColorUtility.ToHtmlStringRGBA(ColorScheme.ParseColor(Config.TextColor * 1.5f));
		if ((Object)(object)field_Internal_Static_VRCPlayer_ != (Object)null && AvatarAuthorId != null && AvatarAuthorId.GameObject.activeInHierarchy)
		{
			((HorizontalOrVerticalLayoutGroup)VerticalGroup).spacing = 15f;
			AvatarName.SetText("<color=#" + text + ">Name: </color><color=#" + text2 + ">" + field_Internal_Static_VRCPlayer_.GetAvatarName() + "</color>");
			AvatarId.SetText("<color=#" + text + ">Id: </color><color=#" + text2 + ">" + field_Internal_Static_VRCPlayer_.GetAvatarId() + "</color>");
			ApiAvatar val = null;
			try
			{
				val = field_Internal_Static_VRCPlayer_.field_Private_ApiAvatar_0;
			}
			catch
			{
			}
			AvatarAuthorName.SetText("<color=#" + text + ">Author Name: </color><color=#" + text2 + ">" + ((val != null) ? ((ApiContentModel<ApiAvatar>)(object)val).authorName : "?") + "</color>");
			AvatarAuthorId.SetText("<color=#" + text + ">Author Id: </color><color=#" + text2 + ">" + ((val != null) ? ((ApiContentModel<ApiAvatar>)(object)val).authorId : "?") + "</color>");
			AvatarVersion.SetText($"<color=#{text}>Version: </color><color=#{text2}>{((val != null) ? ((ApiContentModel<ApiAvatar>)(object)val).version.ToString() : "?")}</color>");
			AvatarUnityVersion.SetText("<color=#" + text + ">Unity Version: </color><color=#" + text2 + ">" + ((val != null) ? ((ApiContentModel<ApiAvatar>)(object)val).unityVersion : "?") + "</color>");
		}
	}
}
