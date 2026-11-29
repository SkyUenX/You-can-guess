using System.Collections.Generic;
using System.Linq;
using Karma.Compat;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Api;

public class QuickMenuPrefabs
{
	internal static GameObject SingleButton = GO("Canvas_QuickMenu(Clone)/Container/Window/QMParent/Menu_Dashboard/ScrollRect/Viewport/VerticalLayoutGroup/Buttons_QuickActions/Button_Respawn");

	internal static GameObject TextButton = GO("Canvas_QuickMenu(Clone)/Container/Window/QMParent/Menu_Settings/Panel_QM_ScrollRect/Viewport/VerticalLayoutGroup/Buttons_Debug/Button_Build");

	internal static GameObject ToggleButton = GO("Canvas_QuickMenu(Clone)/Container/Window/QMParent/Menu_Settings/Panel_QM_ScrollRect/Viewport/VerticalLayoutGroup/Buttons_UI_Elements_Row_1/Button_ToggleQMInfo");

	internal static GameObject ButtonGroup = GO("Canvas_QuickMenu(Clone)/Container/Window/QMParent/Menu_Dashboard/ScrollRect/Viewport/VerticalLayoutGroup/Buttons_QuickActions");

	internal static GameObject ButtonGroupHeader = GO("Canvas_QuickMenu(Clone)/Container/Window/QMParent/Menu_Dashboard/ScrollRect/Viewport/VerticalLayoutGroup/Header_QuickActions");

	internal static GameObject Page = GO("Canvas_QuickMenu(Clone)/Container/Window/QMParent/Menu_Dashboard");

	internal static GameObject Tab = GO("Canvas_QuickMenu(Clone)/Container/Window/Page_Buttons_QM/HorizontalLayoutGroup/Page_Settings");

	internal static GameObject Slider = GO("Canvas_QuickMenu(Clone)/Container/Window/QMParent/Menu_AudioSettings/Content/Audio/VolumeSlider_Master");

	internal static Sprite OnIcon = SP("Canvas_QuickMenu(Clone)/Container/Window/QMParent/Menu_Notifications/Panel_NoNotifications_Message/Icon");

	internal static Sprite PlusIcon = SP("Canvas_QuickMenu(Clone)/Container/Window/QMParent/Menu_Here/ScrollRect/Viewport/VerticalLayoutGroup/Buttons_WorldActions/Button_FavoriteWorld/Icon");

	internal static Sprite XIcon = SP("Canvas_QuickMenu(Clone)/Container/Window/QMParent/Menu_Here/ScrollRect/Viewport/VerticalLayoutGroup/Buttons_WorldActions/Button_FavoriteWorld/Icon_Secondary");

	private static GameObject GO(string path)
	{
		try
		{
			GameObject val = GameObject.Find("UserInterface");
			if ((Object)(object)val == (Object)null)
			{
				return null;
			}
			Transform val2 = val.transform.Find(path);
			return ((Object)(object)val2 == (Object)null) ? null : ((Component)val2).gameObject;
		}
		catch
		{
			return null;
		}
	}

	private static Sprite SP(string path)
	{
		try
		{
			GameObject val = GO(path);
			if ((Object)(object)val == (Object)null)
			{
				return null;
			}
			Image component = val.GetComponent<Image>();
			return ((Object)(object)component == (Object)null) ? null : component.sprite;
		}
		catch
		{
			return null;
		}
	}

	internal static QuickMenu GetQuickMenu()
	{
		return ((IEnumerable<QuickMenu>)Resources.FindObjectsOfTypeAll<QuickMenu>()).FirstOrDefault();
	}

	internal static MenuStateController GetMenuStateController()
	{
		QuickMenu quickMenu = ((IEnumerable<QuickMenu>)Resources.FindObjectsOfTypeAll<QuickMenu>()).FirstOrDefault();
		if (!((Object)(object)quickMenu == (Object)null))
		{
			return ((Component)quickMenu).gameObject.GetComponent<MenuStateController>();
		}
		return null;
	}
}
