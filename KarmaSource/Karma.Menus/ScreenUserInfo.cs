using Il2Cpp;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.Extensions;
using Karma.Modules;
using UnityEngine;

namespace Karma.Menus;

internal class ScreenUserInfo
{
	public static ScreenButton AddOrRemoveFavorite;

	public static void Initialize()
	{
		ScreenButtonGroup screenButtonGroup = ScreenButtonGroup.Create(ScreenButtonGroup.Menu.UserInfo, "Karma");
		if (screenButtonGroup == null)
		{
			return;
		}
		screenButtonGroup.AddButton("Teleport to", () =>
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				APIUser userInfoPageUser = PlayerExtensions.GetUserInfoPageUser();
				if (userInfoPageUser != null)
				{
					VRCPlayer vRCPlayerByUserId = ((ApiModel)userInfoPageUser).id.GetVRCPlayerByUserId();
					if ((Object)(object)vRCPlayerByUserId != (Object)null)
					{
						((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position = ((Component)vRCPlayerByUserId).transform.position;
						QuickMenuExtensions.HidePopup();
					}
				}
			}
			catch
			{
			}
		});
		AddOrRemoveFavorite = screenButtonGroup.AddButton("Save\nAvatar", () =>
		{
			try
			{
				APIUser userInfoPageUser = PlayerExtensions.GetUserInfoPageUser();
				if (userInfoPageUser != null)
				{
					VRCPlayer vRCPlayerByUserId = ((ApiModel)userInfoPageUser).id.GetVRCPlayerByUserId();
					if ((Object)(object)vRCPlayerByUserId != (Object)null && vRCPlayerByUserId.field_Private_ApiAvatar_0 != null)
					{
						AvatarFavorites.KarmaFavorites.AddOrRemove(vRCPlayerByUserId.field_Private_ApiAvatar_0);
					}
				}
			}
			catch
			{
			}
		});
		screenButtonGroup.AddButton("Copy\nUser ID", () =>
		{
			try
			{
				APIUser userInfoPageUser = PlayerExtensions.GetUserInfoPageUser();
				if (userInfoPageUser != null)
				{
					GUIUtility.systemCopyBuffer = ((ApiModel)userInfoPageUser).id;
				}
			}
			catch
			{
			}
		});
		screenButtonGroup.AddButton("Copy\nAvatar ID", () =>
		{
			try
			{
				APIUser userInfoPageUser = PlayerExtensions.GetUserInfoPageUser();
				if (userInfoPageUser != null)
				{
					VRCPlayer vRCPlayerByUserId = ((ApiModel)userInfoPageUser).id.GetVRCPlayerByUserId();
					if ((Object)(object)vRCPlayerByUserId != (Object)null)
					{
						GUIUtility.systemCopyBuffer = vRCPlayerByUserId.GetAvatarId();
					}
				}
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
